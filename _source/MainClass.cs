using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mime;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace wib
{
    enum LogKind { Info, Success, Warning, Error }

    enum DownloadPhase { Searching, Downloading }

    /// <summary>One status update from the running download. Never changes after it was sent to the window.</summary>
    class DownloadProgress
    {
        public string Message;
        public LogKind Kind;
        public DownloadPhase Phase;
        public int Done;
        public int Total;
    }

    /// <summary>Result of a complete run.</summary>
    class DownloadSummary
    {
        public bool PageLoaded;
        public bool Cancelled;
        public int Found;
        public int Saved;
        public int Skipped;
        public int Failed;
    }

    /// <summary>Searches a page (and its sublinks) for images and saves them. Create one object per run.</summary>
    class ImageDownloader
    {
        /// <summary>Images need at least this width if only HiRes images are requested.</summary>
        public const int HiResMinWidth = 1000;

        const int TimeoutMs = 30000;
        const int MaxPageBytes = 16 * 1024 * 1024;
        const int MaxImageBytes = 256 * 1024 * 1024;

        static readonly string[] ImageExtensions =
            { ".jpg", ".jpeg", ".jfif", ".png", ".gif", ".bmp", ".ico", ".webp", ".svg", ".avif", ".tif", ".tiff" };
        // Pages which load images later (lazy loading) keep the real address in one of the data attributes
        static readonly string[] SourceAttributes =
            { "src", "data-src", "data-lazy-src", "data-lazy", "data-original" };
        static readonly string[] SourceSetAttributes =
            { "srcset", "data-srcset", "data-lazy-srcset" };

        readonly Uri startUrl;
        readonly bool searchSublinks;
        readonly bool hiResOnly;
        readonly string outputFolder;
        readonly string userAgent;
        readonly IProgress<DownloadProgress> progress;
        readonly CancellationToken token;
        readonly CookieContainer cookies = new CookieContainer();

        readonly List<Uri> images = new List<Uri>();
        readonly HashSet<string> knownImages = new HashSet<string>();

        DownloadPhase phase = DownloadPhase.Searching;
        int done;
        int total;

        public ImageDownloader(Uri startUrl, bool searchSublinks, bool hiResOnly, string outputFolder, string version,
            IProgress<DownloadProgress> progress, CancellationToken token)
        {
            this.startUrl = startUrl;
            this.searchSublinks = searchSublinks;
            this.hiResOnly = hiResOnly;
            this.outputFolder = outputFolder;
            this.userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) WebImageDownloader/" + version;
            this.progress = progress;
            this.token = token;
        }

        ////////////////////////////////////////////////////
        /// Check the URL entered by the user
        ////////////////////////////////////////////////////
        public static bool TryParseUrl(string input, out Uri url)
        {
            url = null;
            string text = (input ?? "").Trim();
            if (text.Length == 0) { return false; }
            if (text.IndexOf("://", StringComparison.Ordinal) == -1) { text = "https://" + text; }

            Uri parsed;
            if (!Uri.TryCreate(text, UriKind.Absolute, out parsed) || !IsWebUrl(parsed) || parsed.Host.Length == 0) { return false; }
            url = parsed;
            return true;
        }

        ////////////////////////////////////////////////////
        /// Search and download, blocks until finished
        ////////////////////////////////////////////////////
        public DownloadSummary Run()
        {
            DownloadSummary summary = new DownloadSummary();
            try
            {
                summary.PageLoaded = SearchImages();
                summary.Found = images.Count;
                if (summary.PageLoaded) { DownloadImages(summary); }
            }
            catch (OperationCanceledException)
            {
                summary.Cancelled = true;
                summary.Found = images.Count;
            }
            return summary;
        }

        void Report(string message, LogKind kind)
        {
            progress.Report(new DownloadProgress { Message = message, Kind = kind, Phase = phase, Done = done, Total = total });
        }

        ////////////////////////////////////////////////////
        /// Collect the image links of all pages
        ////////////////////////////////////////////////////
        bool SearchImages()
        {
            List<Uri> links = new List<Uri>();
            Uri finalUrl;
            string error;

            if (!SearchPage(startUrl, links, out finalUrl, out error))
            {
                Report("Failed to load URL: " + startUrl + " (" + error + ")", LogKind.Error);
                return false;
            }

            if (searchSublinks)
            {
                HashSet<string> visited = new HashSet<string> { WithoutFragment(startUrl).AbsoluteUri, WithoutFragment(finalUrl).AbsoluteUri };
                List<Uri> pages = new List<Uri>();
                foreach (Uri link in links)
                {
                    if (HasImageExtension(link)) { AddImage(link); }
                    else if ((IsSameSite(link, startUrl) || IsSameSite(link, finalUrl)) && visited.Add(link.AbsoluteUri)) { pages.Add(link); }
                }

                total = pages.Count;
                Report(pages.Count + (pages.Count == 1 ? " sublink found" : " sublinks found"), LogKind.Info);
                foreach (Uri page in pages)
                {
                    bool loaded = SearchPage(page, null, out finalUrl, out error);
                    done++;
                    if (loaded) { Report("Searched: " + page, LogKind.Info); }
                    else { Report("Sublink skipped: " + page + " (" + error + ")", LogKind.Warning); }
                }
            }
            return true;
        }

        /// <summary>Loads one page and remembers its images. Links are added to the list, if there is one.</summary>
        bool SearchPage(Uri url, List<Uri> links, out Uri finalUrl, out string error)
        {
            finalUrl = url;
            string contentType;
            byte[] data = Load(url, "text/html,application/xhtml+xml,*/*;q=0.8", MaxPageBytes, IsPageType, out finalUrl, out contentType, out error);

            if (contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                // The link leads directly to an image
                AddImage(WithoutFragment(url));
                error = null;
                return true;
            }
            if (data == null) { return false; }

            ParsePage(DecodeText(data, contentType), finalUrl, links);
            return true;
        }

        static bool IsPageType(string contentType)
        {
            return contentType.Length == 0
                || contentType.StartsWith("text/", StringComparison.OrdinalIgnoreCase)
                || contentType.IndexOf("html", StringComparison.OrdinalIgnoreCase) != -1;
        }

        void AddImage(Uri url)
        {
            if (knownImages.Add(url.AbsoluteUri)) { images.Add(url); }
        }

        ////////////////////////////////////////////////////
        /// Download all collected images
        ////////////////////////////////////////////////////
        void DownloadImages(DownloadSummary summary)
        {
            phase = DownloadPhase.Downloading;
            done = 0;
            total = images.Count;
            Report(images.Count + (images.Count == 1 ? " image found" : " images found"), images.Count > 0 ? LogKind.Success : LogKind.Warning);

            string date = DateTime.Now.ToString("MM-dd-yyyy HH-mm-ss", CultureInfo.InvariantCulture);
            foreach (Uri image in images)
            {
                token.ThrowIfCancellationRequested();

                Uri finalUrl;
                string contentType, error;
                byte[] data = Load(image, "image/*,*/*;q=0.8", MaxImageBytes, null, out finalUrl, out contentType, out error);
                string extension = data == null ? null : DetectExtension(data);
                int number = done + 1;
                done++;

                if (data == null || extension == null)
                {
                    summary.Failed++;
                    Report(number + ": Failed: " + image + " (" + (error ?? "not an image") + ")", LogKind.Error);
                    continue;
                }

                if (hiResOnly && GetWidth(data, extension) < HiResMinWidth)
                {
                    summary.Skipped++;
                    Report(number + ": Skipped, not HiRes: " + image, LogKind.Warning);
                    continue;
                }

                try
                {
                    string file = Save(data, number + " " + date, extension);
                    summary.Saved++;
                    Report(number + ": Saved: " + Path.GetFileName(file), LogKind.Success);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    summary.Failed++;
                    Report(number + ": Could not save: " + image + " (" + ex.Message + ")", LogKind.Error);
                }
            }
        }

        /// <summary>Saves the original file without changing it. Existing files are never replaced.</summary>
        string Save(byte[] data, string name, string extension)
        {
            Directory.CreateDirectory(outputFolder);
            string file = Path.Combine(outputFolder, name + extension);
            for (int copy = 2; File.Exists(file); copy++) { file = Path.Combine(outputFolder, name + " (" + copy + ")" + extension); }

            try { File.WriteAllBytes(file, data); }
            catch (IOException)
            {
                // Do not leave half an image behind, for example if the disk is full
                try { File.Delete(file); } catch (IOException) { }
                throw;
            }
            return file;
        }

        ////////////////////////////////////////////////////
        /// Load a URL, returns null if it failed
        ////////////////////////////////////////////////////
        byte[] Load(Uri url, string accept, int maxBytes, Func<string, bool> isWantedType, out Uri finalUrl, out string contentType, out string error)
        {
            token.ThrowIfCancellationRequested();
            finalUrl = url;
            contentType = "";
            error = null;
            HttpWebRequest request = null;
            bool complete = false;
            try
            {
                request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = userAgent;
                request.Accept = accept;
                request.Timeout = TimeoutMs;
                request.ReadWriteTimeout = TimeoutMs;
                request.CookieContainer = cookies;
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                // Abort ends a waiting request immediately when the user stops the download
                using (token.Register(request.Abort))
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    finalUrl = response.ResponseUri;
                    contentType = response.ContentType ?? "";
                    if (isWantedType != null && !isWantedType(contentType)) { error = "not a web page"; return null; }

                    using (Stream stream = response.GetResponseStream())
                    using (MemoryStream memory = new MemoryStream())
                    {
                        byte[] buffer = new byte[81920];
                        int count;
                        while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            token.ThrowIfCancellationRequested();
                            memory.Write(buffer, 0, count);
                            if (memory.Length > maxBytes) { error = "file is too large"; return null; }
                        }
                        if (memory.Length < response.ContentLength) { error = "connection was closed too early"; return null; }
                        complete = true;
                        return memory.ToArray();
                    }
                }
            }
            catch (Exception ex) when (ex is WebException || ex is IOException || ex is ProtocolViolationException
                || ex is NotSupportedException || ex is InvalidOperationException || ex is UriFormatException)
            {
                token.ThrowIfCancellationRequested();
                error = Describe(ex);
                return null;
            }
            finally
            {
                // Without this, closing an unfinished response would first wait for the rest of the file
                if (!complete && request != null) { request.Abort(); }
            }
        }

        static string Describe(Exception ex)
        {
            WebException web = ex as WebException;
            HttpWebResponse response = web == null ? null : web.Response as HttpWebResponse;
            if (response == null) { return ex.Message; }
            using (response) { return ((int)response.StatusCode) + " " + response.StatusDescription; }
        }

        static string DecodeText(byte[] data, string contentType)
        {
            string charset = null;
            try { if (contentType.Length > 0) { charset = new ContentType(contentType).CharSet; } }
            catch (FormatException) { }

            if (string.IsNullOrEmpty(charset))
            {
                string head = Encoding.ASCII.GetString(data, 0, Math.Min(data.Length, 2048));
                Match match = Regex.Match(head, "<meta[^>]+charset\\s*=\\s*[\"']?\\s*([\\w-]+)", RegexOptions.IgnoreCase);
                if (match.Success) { charset = match.Groups[1].Value; }
            }

            Encoding encoding = Encoding.UTF8;
            try { if (!string.IsNullOrEmpty(charset)) { encoding = Encoding.GetEncoding(charset.Trim('"', '\'', ' ')); } }
            catch (ArgumentException) { }

            using (StreamReader reader = new StreamReader(new MemoryStream(data), encoding)) { return reader.ReadToEnd(); }
        }

        ////////////////////////////////////////////////////
        /// Find images and links in the HTML code
        ////////////////////////////////////////////////////
        void ParsePage(string html, Uri pageUrl, List<Uri> links)
        {
            Uri baseUrl = pageUrl;
            bool baseFound = false;

            foreach (HtmlTag tag in ReadTags(html))
            {
                Uri url;
                if (tag.Name == "base" && !baseFound)
                {
                    if (TryResolve(baseUrl, tag.Get("href"), out url)) { baseUrl = url; baseFound = true; }
                    continue;
                }

                if (tag.Name == "a" || tag.Name == "area")
                {
                    if (links != null && TryResolve(baseUrl, tag.Get("href"), out url)) { links.Add(url); }
                    continue;
                }

                // Other tags (like script or iframe) only count if the address looks like an image
                bool isImage = tag.Name == "img" || tag.Name == "amp-img"
                    || (tag.Name == "input" && string.Equals(tag.Get("type"), "image", StringComparison.OrdinalIgnoreCase));
                foreach (string attribute in SourceAttributes)
                {
                    if (TryResolve(baseUrl, tag.Get(attribute), out url) && (isImage || HasImageExtension(url))) { AddImage(url); }
                }

                if (!isImage) { continue; }
                foreach (string attribute in SourceSetAttributes)
                {
                    if (TryResolve(baseUrl, LargestOfSourceSet(tag.Get(attribute)), out url)) { AddImage(url); }
                }
            }
        }

        static bool TryResolve(Uri baseUrl, string value, out Uri url)
        {
            url = null;
            if (value == null) { return false; }
            value = value.Replace("\r", "").Replace("\n", "").Replace("\t", "").Trim();
            if (value.Length == 0 || value[0] == '#') { return false; }

            Uri resolved;
            if (!Uri.TryCreate(baseUrl, value, out resolved) || !IsWebUrl(resolved)) { return false; }
            url = WithoutFragment(resolved);
            return true;
        }

        /// <summary>Returns the largest image of a list like "small.jpg 480w, large.jpg 1080w".</summary>
        static string LargestOfSourceSet(string value)
        {
            if (value == null) { return null; }
            string largest = null;
            double largestSize = -1;
            int pos = 0;
            while (true)
            {
                while (pos < value.Length && (char.IsWhiteSpace(value[pos]) || value[pos] == ',')) { pos++; }
                if (pos >= value.Length) { return largest; }

                // The address ends at a space and not at a comma, because addresses can contain commas
                int start = pos;
                while (pos < value.Length && !char.IsWhiteSpace(value[pos])) { pos++; }
                string url = value.Substring(start, pos - start);
                string size = "";
                if (url.EndsWith(",")) { url = url.TrimEnd(','); }
                else
                {
                    int end = value.IndexOf(',', pos);
                    if (end == -1) { end = value.Length; }
                    size = value.Substring(pos, end - pos).Trim();
                    pos = end;
                }

                double number;
                if (size.Length < 2 || !double.TryParse(size.Substring(0, size.Length - 1), NumberStyles.Float, CultureInfo.InvariantCulture, out number)) { number = 1; }
                if (number > largestSize) { largestSize = number; largest = url; }
            }
        }

        static bool IsWebUrl(Uri url) { return url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps; }

        static Uri WithoutFragment(Uri url) { return url.Fragment.Length == 0 ? url : new Uri(url.GetLeftPart(UriPartial.Query)); }

        static bool HasImageExtension(Uri url)
        {
            string path = url.AbsolutePath;
            foreach (string extension in ImageExtensions)
            {
                if (path.EndsWith(extension, StringComparison.OrdinalIgnoreCase)) { return true; }
            }
            return false;
        }

        /// <summary>True for the same website, including its subdomains.</summary>
        static bool IsSameSite(Uri url, Uri site)
        {
            string siteHost = site.Host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? site.Host.Substring(4) : site.Host;
            return url.Host.Equals(siteHost, StringComparison.OrdinalIgnoreCase)
                || url.Host.EndsWith("." + siteHost, StringComparison.OrdinalIgnoreCase);
        }

        ////////////////////////////////////////////////////
        /// Small HTML reader
        ////////////////////////////////////////////////////
        class HtmlTag
        {
            public string Name;
            public readonly Dictionary<string, string> Attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public string Get(string attribute)
            {
                string value;
                return Attributes.TryGetValue(attribute, out value) ? value : null;
            }
        }

        static IEnumerable<HtmlTag> ReadTags(string html)
        {
            int pos = 0;
            while (pos < html.Length && (pos = html.IndexOf('<', pos)) != -1)
            {
                pos++;
                if (string.CompareOrdinal(html, pos, "!--", 0, 3) == 0)
                {
                    int end = html.IndexOf("-->", pos + 3, StringComparison.Ordinal);
                    if (end == -1) { yield break; }
                    pos = end + 3;
                    continue;
                }
                if (pos >= html.Length || !char.IsLetter(html[pos])) { continue; }

                int start = pos;
                while (pos < html.Length && !char.IsWhiteSpace(html[pos]) && html[pos] != '>' && html[pos] != '/') { pos++; }
                HtmlTag tag = new HtmlTag { Name = html.Substring(start, pos - start).ToLowerInvariant() };
                pos = ReadAttributes(html, pos, tag);
                if (pos == -1) { yield break; }
                yield return tag;

                // Text inside of scripts and styles can look like HTML but is none
                if (tag.Name == "script" || tag.Name == "style")
                {
                    pos = html.IndexOf("</" + tag.Name, pos, StringComparison.OrdinalIgnoreCase);
                    if (pos == -1) { yield break; }
                }
            }
        }

        /// <summary>Returns the position after the tag, or -1 if the tag never ends.</summary>
        static int ReadAttributes(string html, int pos, HtmlTag tag)
        {
            while (true)
            {
                while (pos < html.Length && (char.IsWhiteSpace(html[pos]) || html[pos] == '/')) { pos++; }
                if (pos >= html.Length) { return -1; }
                if (html[pos] == '>') { return pos + 1; }

                int start = pos++;
                while (pos < html.Length && !char.IsWhiteSpace(html[pos]) && html[pos] != '=' && html[pos] != '>' && html[pos] != '/') { pos++; }
                string name = html.Substring(start, pos - start);
                string value = "";

                while (pos < html.Length && char.IsWhiteSpace(html[pos])) { pos++; }
                if (pos < html.Length && html[pos] == '=')
                {
                    pos++;
                    while (pos < html.Length && char.IsWhiteSpace(html[pos])) { pos++; }
                    if (pos >= html.Length) { return -1; }

                    char quote = html[pos];
                    if (quote == '"' || quote == '\'')
                    {
                        int end = html.IndexOf(quote, pos + 1);
                        if (end == -1) { return -1; }
                        value = html.Substring(pos + 1, end - pos - 1);
                        pos = end + 1;
                    }
                    else
                    {
                        start = pos;
                        while (pos < html.Length && !char.IsWhiteSpace(html[pos]) && html[pos] != '>') { pos++; }
                        value = html.Substring(start, pos - start);
                    }
                }
                if (!tag.Attributes.ContainsKey(name)) { tag.Attributes.Add(name, WebUtility.HtmlDecode(value)); }
            }
        }

        ////////////////////////////////////////////////////
        /// Recognize images by their content
        ////////////////////////////////////////////////////
        static bool HasBytes(byte[] data, int offset, string text)
        {
            if (data.Length < offset + text.Length) { return false; }
            for (int i = 0; i < text.Length; i++) { if (data[offset + i] != text[i]) { return false; } }
            return true;
        }

        /// <summary>Returns the file extension, or null if the data is not an image.</summary>
        static string DetectExtension(byte[] data)
        {
            if (HasBytes(data, 0, "\u00FF\u00D8\u00FF")) { return ".jpg"; }
            if (HasBytes(data, 0, "\u0089PNG")) { return ".png"; }
            if (HasBytes(data, 0, "GIF8")) { return ".gif"; }
            if (HasBytes(data, 0, "BM") && HasBytes(data, 6, "\0\0\0\0")) { return ".bmp"; }
            if (HasBytes(data, 0, "\0\0\u0001\0")) { return ".ico"; }
            if (HasBytes(data, 0, "RIFF") && HasBytes(data, 8, "WEBP")) { return ".webp"; }
            if (HasBytes(data, 4, "ftypavi")) { return ".avif"; }
            if (HasBytes(data, 0, "II*\0") || HasBytes(data, 0, "MM\0*")) { return ".tif"; }

            string text = Encoding.UTF8.GetString(data, 0, Math.Min(data.Length, 4096)).TrimStart('\uFEFF', ' ', '\r', '\n', '\t');
            if (text.StartsWith("<svg", StringComparison.OrdinalIgnoreCase)) { return ".svg"; }
            bool isXml = text.StartsWith("<?xml", StringComparison.OrdinalIgnoreCase) || text.StartsWith("<!--", StringComparison.Ordinal)
                || text.StartsWith("<!DOCTYPE svg", StringComparison.OrdinalIgnoreCase);
            if (isXml && text.IndexOf("<svg", StringComparison.OrdinalIgnoreCase) != -1
                && text.IndexOf("<html", StringComparison.OrdinalIgnoreCase) == -1) { return ".svg"; }
            return null;
        }

        /// <summary>Returns the width in pixels, or 0 if there is none (like for vector images).</summary>
        static int GetWidth(byte[] data, string extension)
        {
            if (extension == ".svg") { return 0; }
            if (extension == ".webp") { return GetWebpWidth(data); }
            if (extension == ".avif") { return GetAvifWidth(data); }
            try
            {
                using (MemoryStream memory = new MemoryStream(data))
                using (Image image = Image.FromStream(memory, false, false)) { return image.Width; }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ExternalException || ex is OutOfMemoryException) { return 0; }
        }

        // Windows can not open WebP and AVIF with System.Drawing, so the width is read from the file header
        static int GetWebpWidth(byte[] data)
        {
            if (data.Length < 30) { return 0; }
            if (HasBytes(data, 12, "VP8X")) { return 1 + (data[24] | data[25] << 8 | data[26] << 16); }
            if (HasBytes(data, 12, "VP8L")) { return 1 + (data[21] | (data[22] & 0x3F) << 8); }
            if (HasBytes(data, 12, "VP8 ")) { return data[26] | (data[27] & 0x3F) << 8; }
            return 0;
        }

        static int GetAvifWidth(byte[] data)
        {
            int width = 0;
            for (int i = 0; i + 12 <= data.Length && i < 65536; i++)
            {
                if (data[i] != 'i' || !HasBytes(data, i, "ispe")) { continue; }
                width = Math.Max(width, data[i + 8] << 24 | data[i + 9] << 16 | data[i + 10] << 8 | data[i + 11]);
            }
            return width;
        }
    }
}
