using System;
using System.Collections.Generic;
using System.IO;

namespace XRAT.Server
{
    public class Configuration
    {
        private readonly Dictionary<string, string> _table = new Dictionary<string, string>();

        public Configuration()
        {
            LoadFromFile();
        }

        public string GetValue(string key)
        {
            return _table.TryGetValue(key, out var value) ? value : string.Empty;
        }

        public void SetValue(string key, string value)
        {
            _table[key] = value;
        }

        private void LoadFromFile()
        {
            const string configFile = "ip.ini";
            if (!File.Exists(configFile))
            {
                // Create default configuration
                CreateDefaultConfig();
                return;
            }

            try
            {
                var lines = File.ReadAllLines(configFile);
                bool inServerSection = false;

                foreach (var line in lines)
                {
                    var trimmedLine = line.Trim();
                    
                    // Skip empty lines and comments
                    if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith("#") || trimmedLine.StartsWith(";"))
                        continue;

                    // Check for [Server] section
                    if (trimmedLine == "[Server]")
                    {
                        inServerSection = true;
                        continue;
                    }

                    if (inServerSection)
                    {
                        var parts = trimmedLine.Split(new char[] { '=' }, 2);
                        if (parts.Length == 2)
                        {
                            var key = parts[0].Trim();
                            var value = parts[1].Trim().Trim('"');
                            _table[key] = value;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Failed to load configuration: {ex.Message}");
            }
        }

        private void CreateDefaultConfig()
        {
            _table["IP"] = "127.0.0.1";
            _table["Port"] = "4000";
            _table["Password"] = "dhhdf23";
        }

        public string ServerIP => GetValue("IP");
        public int ServerPort => int.TryParse(GetValue("Port"), out var port) ? port : 4000;
        public string Password => GetValue("Password");
    }
}
