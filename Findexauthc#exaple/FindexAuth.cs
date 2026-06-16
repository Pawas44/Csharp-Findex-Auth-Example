using System;
using System.Net;
using System.Text;
using System.IO;
using System.Threading;
using System.Security.Principal;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Net.Security;

// ============================================================
//  FindexAuth SDK v3 — mirrors findexauth.online REST API
//  Drop-in for your project: using FindexAuth;
//  Usage:
//    var auth = new api("AppName", "", "YOUR_APP_SECRET", "1.0");
//    auth.init();
//    auth.login("username", "password");
//    if (auth.response.success) { /* success */ }
// ============================================================

namespace FindexAuth
{
    public class api
    {
        // ── Public fields ────────────────────────────────────────────
        public string name, secret, version, apiUrl, rsaPublicKey;
        public static long responseTime;

        public user_data_class  user_data = new user_data_class();
        public app_data_class   app_data  = new app_data_class();
        public response_class   response  = new response_class();

        // ── Private ──────────────────────────────────────────────────
        private bool initialized   = false;
        private bool heartbeatActive = false;

        // ── Constructor ──────────────────────────────────────────────
        /// <summary>
        /// ownerid parameter is ignored — only name, secret, version and apiUrl matter.
        /// </summary>
        public api(string name, string ownerid, string secret, string version,
                   string apiUrl = "https://findexauth.online", string rsaPubKey = "")
        {
            this.name    = name;
            this.secret  = secret;
            this.version = version;
            this.apiUrl  = apiUrl.TrimEnd('/');
            this.rsaPublicKey = rsaPubKey;

            // Force TLS 1.2 so Hostinger HTTPS works
            ServicePointManager.SecurityProtocol |=
                (SecurityProtocolType)3072; // Tls12

            // Accept any SSL cert (handles self-signed / Let's Encrypt chain issues)
            ServicePointManager.ServerCertificateValidationCallback =
                delegate { return true; };
        }

        // ────────────────────────────────────────────────────────────
        //  init()  — call this once when the form loads
        // ────────────────────────────────────────────────────────────
        public void init()
        {
            if (initialized) return;

            if (string.IsNullOrEmpty(rsaPublicKey)) {
                // Warning: Fetching public key from server is insecure against MITM.
                // It is strongly recommended to hardcode rsaPubKey in the api() constructor.
                string pkJson = Get("/api/1.3/public-key");
                var pk = Parse(pkJson, false);
                if (pk.ok) this.rsaPublicKey = pk.Get("public_key");
            }

            var sw = Stopwatch.StartNew();
            string json = Post("/api/1.3/app-info",
                $"{{\"app_name\":\"{J(name)}\",\"app_secret\":\"{J(secret)}\"}}");
            sw.Stop();
            responseTime = sw.ElapsedMilliseconds;

            var r = Parse(json);
            if (!r.ok)
            {
                response.success = false;
                response.message = r.message ?? "Failed to connect to auth server.";
                return;
            }

            response.success = true;
            response.message = "Initialized.";
            initialized = true;
        }

        // ────────────────────────────────────────────────────────────
        //  login()  — username + password auth
        // ────────────────────────────────────────────────────────────
        public void login(string username, string pass)
        {
            if (!initialized) { init(); if (!initialized) return; }

            string body = $"{{" +
                $"\"app_name\":\"{J(name)}\"," +
                $"\"app_secret\":\"{J(secret)}\"," +
                $"\"username\":\"{J(username)}\"," +
                $"\"password\":\"{J(pass)}\"," +
                $"\"hwid\":\"{J(GetHWID())}\"," +
                $"\"version\":\"{J(version)}\"" +
                $"}}";

            string json = Post("/api/1.3/login", body);
            var r = Parse(json);

            response.success = r.ok;
            response.message = r.message ?? (r.ok ? "Login successful." : "Login failed.");

            if (r.ok)
            {
                user_data.username    = r.Get("username");
                user_data.level       = r.Get("level");
                user_data.hwid        = r.Get("hwid");
                user_data.expiry      = r.Get("expiry");
                user_data.license_key = r.Get("license_key");
            }
        }

        // ────────────────────────────────────────────────────────────
        //  license()  — login with key only (Step 1 of key flow)
        //  After this check response.needs_registration:
        //    true  → call register_key(response.validated_key, user, pass)
        //    false → already logged in via existing account
        // ────────────────────────────────────────────────────────────
        public void license(string key)
        {
            if (!initialized) { init(); if (!initialized) return; }

            string body = $"{{" +
                $"\"app_name\":\"{J(name)}\"," +
                $"\"app_secret\":\"{J(secret)}\"," +
                $"\"key\":\"{J(key)}\"," +
                $"\"hwid\":\"{J(GetHWID())}\"," +
                $"\"version\":\"{J(version)}\"" +
                $"}}";

            string json = Post("/api/1.3/login-key", body);
            var r = Parse(json);

            response.success           = r.ok;
            response.message           = r.message ?? "";
            response.needs_registration = r.Bool("needs_registration");
            response.validated_key      = r.Get("key") ?? key;

            if (r.ok && !response.needs_registration)
            {
                user_data.username    = r.Get("username");
                user_data.level       = r.Get("level");
                user_data.hwid        = r.Get("hwid");
                user_data.expiry      = r.Get("expiry");
                user_data.license_key = r.Get("license_key");
            }
        }

        // ────────────────────────────────────────────────────────────
        //  register_key()  — Step 2 of key flow
        // ────────────────────────────────────────────────────────────
        public void register_key(string key, string username, string pass)
        {
            if (!initialized) { init(); if (!initialized) return; }

            string body = $"{{" +
                $"\"app_name\":\"{J(name)}\"," +
                $"\"app_secret\":\"{J(secret)}\"," +
                $"\"key\":\"{J(key)}\"," +
                $"\"username\":\"{J(username)}\"," +
                $"\"password\":\"{J(pass)}\"," +
                $"\"hwid\":\"{J(GetHWID())}\"," +
                $"\"version\":\"{J(version)}\"" +
                $"}}";

            string json = Post("/api/1.3/register-key", body);
            var r = Parse(json);

            response.success        = r.ok;
            response.message        = r.message ?? "";
            response.username_taken = r.Bool("username_taken");

            if (r.ok)
            {
                user_data.username    = r.Get("username");
                user_data.level       = r.Get("level");
                user_data.hwid        = r.Get("hwid");
                user_data.expiry      = r.Get("expiry");
                user_data.license_key = r.Get("license_key");
            }
        }

        // ────────────────────────────────────────────────────────────
        //  checkblack()  — returns true if NOT blacklisted
        // ────────────────────────────────────────────────────────────
        public bool checkblack()
        {
            if (!initialized) return false;
            string json = Post("/api/1.3/check-blacklist",
                $"{{\"app_name\":\"{J(name)}\",\"app_secret\":\"{J(secret)}\",\"hwid\":\"{J(GetHWID())}\"}}");
            return Parse(json).ok;
        }

        // ────────────────────────────────────────────────────────────
        //  heartbeat()  — manual session check
        // ────────────────────────────────────────────────────────────
        public bool heartbeat()
        {
            if (!initialized || string.IsNullOrEmpty(user_data.username)) return true;
            string json = Post("/api/1.3/heartbeat",
                $"{{\"app_name\":\"{J(name)}\",\"app_secret\":\"{J(secret)}\"," +
                $"\"username\":\"{J(user_data.username)}\",\"hwid\":\"{J(GetHWID())}\"}}");
            var r = Parse(json);
            response.success = r.ok;
            response.message = r.message ?? "";
            return r.ok;
        }

        // ────────────────────────────────────────────────────────────
        //  StartHeartbeat()  — background thread, kills app if banned
        // ────────────────────────────────────────────────────────────
        public void StartHeartbeat(int intervalSeconds = 30)
        {
            if (heartbeatActive) return;
            heartbeatActive = true;

            var t = new Thread(() =>
            {
                while (heartbeatActive)
                {
                    Thread.Sleep(intervalSeconds * 1000);
                    if (string.IsNullOrEmpty(user_data.username)) continue;

                    try
                    {
                        string json = Post("/api/1.3/heartbeat",
                            $"{{\"app_name\":\"{J(name)}\",\"app_secret\":\"{J(secret)}\"," +
                            $"\"username\":\"{J(user_data.username)}\",\"hwid\":\"{J(GetHWID())}\"}}");

                        var r = Parse(json);
                        if (!r.ok && !string.IsNullOrEmpty(r.message))
                        {
                            System.Windows.Forms.MessageBox.Show(
                                r.message, "Session Ended",
                                System.Windows.Forms.MessageBoxButtons.OK,
                                System.Windows.Forms.MessageBoxIcon.Warning);
                            Environment.Exit(1);
                        }
                    }
                    catch { /* network blip – ignore */ }
                }
            });
            t.IsBackground = true;
            t.Name = "FindexAuth-Heartbeat";
            t.Start();
        }

        public void StopHeartbeat() => heartbeatActive = false;

        // ────────────────────────────────────────────────────────────
        //  get_var()
        // ────────────────────────────────────────────────────────────
        public string get_var(string var_name)
        {
            if (!initialized) return null;
            string json = Post("/api/1.3/var",
                $"{{\"app_name\":\"{J(name)}\",\"app_secret\":\"{J(secret)}\",\"var_name\":\"{J(var_name)}\"}}");
            var r = Parse(json);
            if (!r.ok) return null;
            return r.Get("data");
        }

        // ────────────────────────────────────────────────────────────
        //  webhook()
        // ────────────────────────────────────────────────────────────
        public void webhook(string webid, string param)
        {
            if (!initialized) return;
            string json = Post("/api/1.3/webhook",
                $"{{\"app_name\":\"{J(name)}\",\"app_secret\":\"{J(secret)}\",\"webid\":\"{J(webid)}\",\"params\":\"{J(param)}\"}}");
            var r = Parse(json);
            response.success = r.ok;
            response.message = r.message ?? "";
        }

        // ────────────────────────────────────────────────────────────
        //  download_file()
        // ────────────────────────────────────────────────────────────
        public byte[] download_file(string fileid)
        {
            if (!initialized) return null;
            string json = Post("/api/1.3/file",
                $"{{\"app_name\":\"{J(name)}\",\"app_secret\":\"{J(secret)}\",\"fileid\":\"{J(fileid)}\"}}");
            var r = Parse(json);
            if (!r.ok) {
                response.success = false;
                response.message = r.message ?? "Failed to download file.";
                return null;
            }
            
            string hexData = r.Get("contents");
            if (string.IsNullOrEmpty(hexData)) return null;
            
            try {
                // Convert hex string to byte array
                byte[] bytes = new byte[hexData.Length / 2];
                for (int i = 0; i < bytes.Length; i++) {
                    bytes[i] = Convert.ToByte(hexData.Substring(i * 2, 2), 16);
                }
                return bytes;
            } catch { return null; }
        }

        // ────────────────────────────────────────────────────────────
        //  log()
        // ────────────────────────────────────────────────────────────
        public void log(string message)
        {
            try
            {
                Post("/api/1.3/log",
                    $"{{\"app_name\":\"{J(name)}\",\"app_secret\":\"{J(secret)}\"," +
                    $"\"username\":\"{J(user_data.username ?? "")}\",\"message\":\"{J(message)}\"}}");
            }
            catch { }
        }

        // ────────────────────────────────────────────────────────────
        //  HWID
        // ────────────────────────────────────────────────────────────
        public static string GetHWID()
        {
            try { 
                string result = "";
                var p = new Process();
                p.StartInfo.FileName = "cmd.exe";
                p.StartInfo.Arguments = "/c wmic diskdrive get serialnumber";
                p.StartInfo.UseShellExecute = false;
                p.StartInfo.RedirectStandardOutput = true;
                p.StartInfo.CreateNoWindow = true;
                p.Start();
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();
                
                string[] lines = output.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                if (lines.Length > 1) {
                    result = lines[1].Trim();
                }
                
                if (string.IsNullOrEmpty(result)) 
                    result = WindowsIdentity.GetCurrent().User?.Value ?? Environment.MachineName;
                
                return result.Replace(" ", "");
            }
            catch { return Environment.MachineName; }
        }

        // ────────────────────────────────────────────────────────────
        //  HTTP GET — plain string via WebClient
        // ────────────────────────────────────────────────────────────
        private string Get(string endpoint)
        {
            try
            {
                using (var wc = new WebClient())
                {
                    wc.Proxy = null;
                    wc.Headers["User-Agent"] = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                    return wc.DownloadString(apiUrl + endpoint);
                }
            }
            catch { return "{}"; }
        }

        // ────────────────────────────────────────────────────────────
        //  HTTP POST — plain JSON body via WebClient
        // ────────────────────────────────────────────────────────────
        private string Post(string endpoint, string jsonBody)
        {
            try
            {
                using (var wc = new WebClient())
                {
                    wc.Proxy = null;
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.Headers[HttpRequestHeader.Accept]      = "application/json";
                    wc.Headers["User-Agent"] = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                    byte[] raw = wc.UploadData(apiUrl + endpoint, "POST",
                                               Encoding.UTF8.GetBytes(jsonBody));
                    return Encoding.UTF8.GetString(raw);
                }
            }
            catch (Exception ex)
            {
                return $"{{\"success\":false,\"message\":\"Connection failed: {ex.Message.Replace("\"", "'")}\"}}";
            }
        }

        // ────────────────────────────────────────────────────────────
        //  JSON escape helper (no external libs needed)
        // ────────────────────────────────────────────────────────────
        private string J(string s) =>
            (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"")
                     .Replace("\n", "\\n").Replace("\r", "\\r");

        // ────────────────────────────────────────────────────────────
        //  Lightweight JSON parser — extracts flat key/value pairs
        // ────────────────────────────────────────────────────────────
        private ParsedJson Parse(string json, bool verifySig = true)
        {
            var p = new ParsedJson();
            if (string.IsNullOrWhiteSpace(json)) return p;

            // success
            p.ok = json.Contains("\"success\":true") || json.Contains("\"success\": true");

            // message — string value
            p.message = ExtractStr(json, "message");

            // store raw json for sub-queries
            p.raw = json;

            // Security check
            if (verifySig)
            {
                string sig = ExtractStr(json, "__sig");
                if (string.IsNullOrEmpty(sig) || !VerifySignature(json, sig))
                {
                    p.ok = false;
                    p.message = "Security Error: Signature verification failed. Possible server spoofing detected.";
                }
            }

            return p;
        }

        private bool VerifySignature(string json, string signature)
        {
            try {
                int sigIdx = json.IndexOf(",\"__sig\"");
                if (sigIdx < 0) return false;
                string payload = json.Substring(0, sigIdx) + "}";
                
                byte[] dataToVerify = Encoding.UTF8.GetBytes(payload);
                byte[] sigBytes = Convert.FromBase64String(signature);

                // Note: ImportSubjectPublicKeyInfo is available in .NET Core 3.0+ and .NET 5+
                using (var rsa = RSA.Create()) {
                    rsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(this.rsaPublicKey), out _);
                    return rsa.VerifyData(dataToVerify, sigBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                }
            } catch { return false; }
        }

        private string ExtractStr(string json, string key)
        {
            string search = $"\"{key}\":";
            int idx = json.IndexOf(search, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return null;
            int start = idx + search.Length;
            while (start < json.Length && (json[start] == ' ' || json[start] == '\t')) start++;
            if (start >= json.Length) return null;
            char first = json[start];
            if (first == '"')
            {
                int end = json.IndexOf('"', start + 1);
                if (end < 0) return null;
                return json.Substring(start + 1, end - start - 1);
            }
            if (first == 'n') return null; // null
            // number / bool
            int eend = start;
            while (eend < json.Length && json[eend] != ',' && json[eend] != '}') eend++;
            return json.Substring(start, eend - start).Trim();
        }

        private class ParsedJson
        {
            public bool   ok      = false;
            public string message = null;
            public string raw     = "";

            // Get a string value from any nesting level (searches "data" sub-object first)
            public string Get(string key)
            {
                // Try inside "data":{...} first
                int di = raw.IndexOf("\"data\":");
                if (di >= 0)
                {
                    int ob = raw.IndexOf('{', di + 7);
                    if (ob >= 0)
                    {
                        int cb = raw.IndexOf('}', ob);
                        if (cb >= 0)
                        {
                            string sub = raw.Substring(ob, cb - ob + 1);
                            string v = ExtractStr(sub, key);
                            if (v != null) return v;
                        }
                    }
                }
                return ExtractStr(raw, key);
            }

            public bool Bool(string key)
            {
                string v = Get(key);
                return v == "true" || v == "1";
            }
        }

        // ────────────────────────────────────────────────────────────
        //  Error log
        // ────────────────────────────────────────────────────────────
        public static void error(string message)
        {
            try
            {
                Directory.CreateDirectory("Logs");
                File.AppendAllText(Path.Combine("Logs", "ErrorLogs.txt"),
                    $"{DateTime.Now} > {message}{Environment.NewLine}");
            }
            catch { }
        }

        // ────────────────────────────────────────────────────────────
        //  Public data classes
        // ────────────────────────────────────────────────────────────
        public class user_data_class
        {
            public string username    { get; set; }
            public string hwid        { get; set; }
            public string expiry      { get; set; }
            public string level       { get; set; }
            public string license_key { get; set; }
            public string ip          { get; set; }
        }

        public class app_data_class
        {
            public string version      { get; set; }
            public string status       { get; set; }
            public string downloadLink { get; set; }
        }

        public class response_class
        {
            public bool   success            { get; set; }
            public string message            { get; set; }
            public bool   needs_registration { get; set; }
            public bool   username_taken     { get; set; }
            public string validated_key      { get; set; }
        }
    }
}
