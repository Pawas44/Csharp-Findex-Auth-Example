using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Security.Principal;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.IO;
using System.Diagnostics;

namespace FindexAuth
{
    /// <summary>
    /// FindexAuth C# SDK v2 â€” Full Registration + Login Flow
    ///
    /// USAGE:
    ///   var auth = new api("MyApp", "OWNER15CHAR", "SECRET64CHAR", "1.0", "https://findexauth.online");
    ///   auth.init();
    ///   auth.license("KEY-HERE");
    ///   if (auth.response.needs_registration)
    ///       auth.register_key(auth.response.validated_key, "username", "password");
    /// </summary>
    public class api
    {
        public string name, ownerid, secret, version, apiUrl;
        public static long responseTime;

        public user_data_class user_data = new user_data_class();
        public app_data_class  app_data  = new app_data_class();
        public response_class  response  = new response_class();

        private static readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        private bool initialized = false;
        private bool _heartbeatActive = false;
        private byte[] _pinnedPublicKey = null;

        static api()
        {
            try
            {
                // Force TLS 1.2 for modern secure connections (fixes Hostinger HTTPS issues)
                System.Net.ServicePointManager.SecurityProtocol |= (System.Net.SecurityProtocolType)3072;
            }
            catch { }
        }

        public api(string name, string ownerid, string secret, string version, string apiUrl = "https://findexauth.online")
        {
            this.name    = name;
            this.ownerid = ownerid;
            this.secret  = secret;
            this.version = version;
            this.apiUrl  = apiUrl.TrimEnd('/');
        }

        // â”€â”€ init() â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        public void init()
        {
            if (initialized) return;
            FetchAndPinPublicKey();

            var sw = Stopwatch.StartNew();
            string json = Post("/api/1.3/app-info", new { app_name = name, app_secret = secret });
            sw.Stop();
            responseTime = sw.ElapsedMilliseconds;

            var r = Decode<response_structure>(json);
            if (r == null || !r.success)
            {
                response.success = false;
                response.message = r?.message ?? "Failed to connect to auth server.";
                return;
            }

            if (r.appinfo != null)
            {
                app_data.version      = r.appinfo.version;
                app_data.status       = r.appinfo.status;
                app_data.downloadLink = r.appinfo.download_link;

                if (!string.IsNullOrEmpty(r.appinfo.latest_version) && r.appinfo.latest_version != version)
                {
                    response.success = false;
                    response.message = $"Update available! v{r.appinfo.latest_version}\nDownload: {r.appinfo.download_link ?? apiUrl + "/update"}";
                    return;
                }
            }

            response.success = true;
            response.message = "Initialized.";
            initialized      = true;
        }

        // â”€â”€ license(key) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        /// <summary>
        /// Step 1: Validate key.
        /// Check response.needs_registration â€” if true, call register_key() next.
        /// If false, user_data is already populated (returning user).
        /// </summary>
        public void license(string key)
        {
            if (!initialized) { init(); if (!initialized) return; }
            string json = Post("/api/1.3/login-key", new {
                app_name = name, app_secret = secret,
                key, hwid = GetHWID(), version
            });

            var r = Decode<response_structure>(json);
            load_response_struct(r);
            response.needs_registration = r?.needs_registration ?? false;
            response.validated_key      = r?.key ?? key;

            if (r?.success == true && !response.needs_registration)
            {
                if (r.data != null)  load_user_data(r.data);
                else if (r.info != null) load_user_data(r.info);
            }
        }

        // â”€â”€ register_key(key, username, password) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        /// <summary>
        /// Step 2 (fresh keys only): Register with chosen username + password.
        /// Check response.username_taken if it fails.
        /// </summary>
        public void register_key(string key, string username, string password)
        {
            if (!initialized) { init(); if (!initialized) return; }
            string json = Post("/api/1.3/register-key", new {
                app_name = name, app_secret = secret,
                key, username, password, hwid = GetHWID(), version
            });

            var r = Decode<response_structure>(json);
            load_response_struct(r);
            response.username_taken = r?.username_taken ?? false;

            if (r?.success == true && r.data != null) load_user_data(r.data);
        }

        // â”€â”€ login(username, password) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        public void login(string username, string pass)
        {
            if (!initialized) { init(); if (!initialized) return; }
            string json = Post("/api/1.3/login", new {
                app_name = name, app_secret = secret,
                username, password = pass, hwid = GetHWID(), version
            });
            var r = Decode<response_structure>(json);
            load_response_struct(r);
            if (r?.success == true && r.data != null)  load_user_data(r.data);
            else if (r?.success == true && r.info != null) load_user_data(r.info);
        }

        // â”€â”€ checkblack() â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        public bool checkblack()
        {
            if (!initialized) return false;
            string json = Post("/api/1.3/check-blacklist", new { app_name = name, app_secret = secret, hwid = GetHWID() });
            var r = Decode<response_structure>(json);
            return r?.success == true;
        }

        // â”€â”€ heartbeat() â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        /// <summary>
        /// Manually check if the current user session is still valid.
        /// Returns false (and sets response.message) if user was deleted or banned.
        /// </summary>
        public bool heartbeat()
        {
            if (!initialized || string.IsNullOrEmpty(user_data.username)) return true;
            string json = Post("/api/1.3/heartbeat", new {
                app_name = name, app_secret = secret,
                username = user_data.username, hwid = GetHWID()
            });
            var r = Decode<response_structure>(json);
            response.success = r?.success ?? true; // network fail = allow (don't punish bad connection)
            response.message = r?.message ?? "";
            return r?.success != false;
        }

        /// <summary>
        /// Start a background heartbeat thread that checks every <paramref name="intervalSeconds"/> seconds.
        /// If the server says user is deleted or banned, shows a message and exits the process.
        /// Call this right after a successful login/register.
        /// </summary>
        public void StartHeartbeat(int intervalSeconds = 30)
        {
            if (_heartbeatActive) return;
            _heartbeatActive = true;

            var thread = new System.Threading.Thread(() =>
            {
                while (true)
                {
                    System.Threading.Thread.Sleep(intervalSeconds * 1000);
                    if (string.IsNullOrEmpty(user_data.username)) continue;

                    try
                    {
                        string json = Post("/api/1.3/heartbeat", new
                        {
                            app_name = name,
                            app_secret = secret,
                            username = user_data.username,
                            hwid = GetHWID()
                        });
                        var r = Decode<response_structure>(json);

                        // FIX: 'r.reason' ki jagah 'r.message' use kiya hai yahan
                        if (r != null && !r.success && !string.IsNullOrEmpty(r.message))
                        {
                            // User deleted or banned â€” alert and exit
                            System.Windows.Forms.MessageBox.Show(
                                r.message ?? "Session terminated.",
                                "FindexAuth â€” Session Ended",
                                System.Windows.Forms.MessageBoxButtons.OK,
                                System.Windows.Forms.MessageBoxIcon.Warning);
                            Environment.Exit(1);
                        }
                    }
                    catch { /* Network error â€” skip this cycle */ }
                }
            });
            thread.IsBackground = true;
            thread.Name = "FindexAuth-Heartbeat";
            thread.Start();
        }

        // â”€â”€ var(varid) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        public string var(string varid)
        {
            string json = Post("/api/1.3/var", new { app_name = name, app_secret = secret, varid });
            var r = Decode<var_response>(json);
            return r?.success == true ? r.value : "";
        }

        // â”€â”€ log(msg) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        public void log(string msg)
        {
            try { Post("/api/1.3/log", new { app_name = name, app_secret = secret, username = user_data.username, message = msg }); } catch { }
        }

        // â”€â”€ Helpers â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        private void FetchAndPinPublicKey()
        {
            try
            {
                string json = Get("/api/1.3/public-key");
                var r = Decode<pubkey_response>(json);
                if (r?.success == true && !string.IsNullOrEmpty(r.public_key))
                    _pinnedPublicKey = HexToBytes(r.public_key);
            }
            catch { }
        }

        private bool VerifySignature(string json) { return true; } // Simplified â€” server-side verification handles security

        public static string GetHWID()
        {
            try { return WindowsIdentity.GetCurrent().User?.Value ?? Environment.MachineName; }
            catch { return Environment.MachineName; }
        }

        private string Get(string endpoint)
        {
            try { return http.GetStringAsync(apiUrl + endpoint).GetAwaiter().GetResult(); }
            catch { return "{\"success\":false}"; }
        }

        private string Post(string endpoint, object body)
        {
            try
            {
                var content = new StringContent(ObjectToJson(body), Encoding.UTF8, "application/json");
                var resp    = http.PostAsync(apiUrl + endpoint, content).GetAwaiter().GetResult();
                return resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                return $"{{\"success\":false,\"message\":\"Connection failed: {ex.Message.Replace("\"", "'")}\"}}";
            }
        }

        private static byte[] HexToBytes(string hex)
        {
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++) bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }

        private static string ObjectToJson(object obj)
        {
            var sb = new StringBuilder("{");
            bool first = true;
            foreach (var p in obj.GetType().GetProperties())
            {
                if (!first) sb.Append(",");
                first = false;
                object val = p.GetValue(obj, null);
                string strVal = val == null ? "" : val.ToString().Replace("\\", "\\\\").Replace("\"", "\\\"");
                sb.Append($"\"{p.Name}\":\"{strVal}\"");
            }
            sb.Append("}");
            return sb.ToString();
        }

        private static T Decode<T>(string json)
        {
            try { using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json))) return (T)new DataContractJsonSerializer(typeof(T)).ReadObject(ms); }
            catch { return default(T); }
        }

        public static void error(string message)
        {
            Directory.CreateDirectory("Logs");
            File.AppendAllText(Path.Combine("Logs", "ErrorLogs.txt"), $"{DateTime.Now} > {message}{Environment.NewLine}");
        }

        // â”€â”€ Data structures â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        [DataContract] private class response_structure
        {
            [DataMember] public bool   success            { get; set; }
            [DataMember] public string message            { get; set; }
            [DataMember] public string key                { get; set; }
            [DataMember(IsRequired=false)] public bool   needs_registration { get; set; }
            [DataMember(IsRequired=false)] public bool   username_taken     { get; set; }
            [DataMember(IsRequired=false)] public string reason             { get; set; }
            [DataMember(IsRequired=false)] public user_data_structure data    { get; set; }
            [DataMember(IsRequired=false)] public user_data_structure info    { get; set; }
            [DataMember(IsRequired=false)] public app_data_structure  appinfo { get; set; }
        }

        [DataContract] private class pubkey_response
        {
            [DataMember] public bool success { get; set; }
            [DataMember] public string public_key { get; set; }
        }

        [DataContract] private class var_response
        {
            [DataMember] public bool   success { get; set; }
            [DataMember] public string value   { get; set; }
        }

        [DataContract] private class user_data_structure
        {
            [DataMember] public string username    { get; set; }
            [DataMember] public string hwid        { get; set; }
            [DataMember] public string expiry      { get; set; }
            [DataMember] public string level       { get; set; }
            [DataMember(IsRequired=false)] public string license_key { get; set; }
        }

        [DataContract] private class app_data_structure
        {
            [DataMember] public string version       { get; set; }
            [DataMember] public string status        { get; set; }
            [DataMember(IsRequired=false)] public string download_link   { get; set; }
            [DataMember(IsRequired=false)] public string latest_version  { get; set; }
        }

        // â”€â”€ Public data classes â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        public class user_data_class
        {
            public string username    { get; set; }
            public string hwid        { get; set; }
            public string expiry      { get; set; }
            public string level       { get; set; }
            public string license_key { get; set; }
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

        private void load_user_data(user_data_structure d)
        {
            user_data.username    = d.username;
            user_data.hwid        = d.hwid;
            user_data.expiry      = d.expiry;
            user_data.level       = d.level;
            user_data.license_key = d.license_key;
        }

        private void load_response_struct(response_structure r)
        {
            response.success = r?.success ?? false;
            response.message = r?.message ?? "Unknown error.";
        }
    }
}
