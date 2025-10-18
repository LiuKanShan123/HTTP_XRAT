using System;
using System.Collections.Generic;
using System.Text;

namespace XRAT.Server
{
    public class SimpleJson
    {
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

        public void Set(string key, string value)
        {
            _values[key] = value ?? string.Empty;
        }

        public void Set(string key, int value)
        {
            _values[key] = value.ToString();
        }

        public void Set(string key, long value)
        {
            _values[key] = value.ToString();
        }

        public string Get(string key)
        {
            return _values.TryGetValue(key, out var value) ? value : string.Empty;
        }

        public int GetInt(string key)
        {
            return int.TryParse(Get(key), out var value) ? value : 0;
        }

        public long GetLong(string key)
        {
            return long.TryParse(Get(key), out var value) ? value : 0;
        }

        public bool HasKey(string key)
        {
            return _values.ContainsKey(key);
        }

        public override string ToString()
        {
            if (_values.Count == 0)
                return "{}";

            var sb = new StringBuilder();
            sb.Append("{");
            
            var first = true;
            foreach (var kvp in _values)
            {
                if (!first)
                    sb.Append(",");
                
                sb.Append($"\"{kvp.Key}\":\"{EscapeJsonString(kvp.Value)}\"");
                first = false;
            }
            
            sb.Append("}");
            return sb.ToString();
        }

        private string EscapeJsonString(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return input.Replace("\\", "\\\\")
                       .Replace("\"", "\\\"")
                       .Replace("\n", "\\n")
                       .Replace("\r", "\\r")
                       .Replace("\t", "\\t");
        }

        public static SimpleJson Parse(string json)
        {
            var result = new SimpleJson();
            if (string.IsNullOrEmpty(json) || json == "{}")
                return result;

            try
            {
                // Simple JSON parsing - assumes format: {"key":"value","key2":"value2"}
                json = json.Trim();
                if (!json.StartsWith("{") || !json.EndsWith("}"))
                    return result;

                json = json.Substring(1, json.Length - 2); // Remove { and }
                var pairs = json.Split(',');

                foreach (var pair in pairs)
                {
                    var trimmedPair = pair.Trim();
                    var colonIndex = trimmedPair.IndexOf(':');
                    if (colonIndex > 0)
                    {
                        var key = trimmedPair.Substring(0, colonIndex).Trim().Trim('"');
                        var value = trimmedPair.Substring(colonIndex + 1).Trim().Trim('"');
                        result.Set(key, value);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Failed to parse JSON: {ex.Message}");
            }

            return result;
        }
    }
}
