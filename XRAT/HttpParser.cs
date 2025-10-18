using System;
using System.Collections.Generic;
using System.Text;

namespace XRAT.Server
{
    public class HttpParser
    {
        public class HttpRequest
        {
            public string Method { get; set; }
            public string Path { get; set; }
            public string Version { get; set; }
            public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
            public string Body { get; set; }
            public Dictionary<string, string> QueryParameters { get; set; } = new Dictionary<string, string>();
        }

        public static HttpRequest ParseRequest(string rawRequest)
        {
            var request = new HttpRequest();
            
            if (string.IsNullOrEmpty(rawRequest))
                return request;

            try
            {
                var lines = rawRequest.Split(new[] { "\r\n" }, StringSplitOptions.None);
                if (lines.Length == 0)
                    return request;

                // Parse request line
                var requestLine = lines[0];
                var requestParts = requestLine.Split(' ');
                if (requestParts.Length >= 3)
                {
                    request.Method = requestParts[0];
                    request.Version = requestParts[2];

                    var pathAndQuery = requestParts[1];
                    var queryIndex = pathAndQuery.IndexOf('?');
                    if (queryIndex >= 0)
                    {
                        request.Path = pathAndQuery.Substring(0, queryIndex);
                        var queryString = pathAndQuery.Substring(queryIndex + 1);
                        ParseQueryString(queryString, request.QueryParameters);
                    }
                    else
                    {
                        request.Path = pathAndQuery;
                    }
                }

                // Parse headers
                int headerEndIndex = -1;
                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrEmpty(lines[i]))
                    {
                        headerEndIndex = i;
                        break;
                    }

                    var colonIndex = lines[i].IndexOf(':');
                    if (colonIndex > 0)
                    {
                        var headerName = lines[i].Substring(0, colonIndex).Trim();
                        var headerValue = lines[i].Substring(colonIndex + 1).Trim();
                        request.Headers[headerName] = headerValue;
                    }
                }

                // Parse body
                if (headerEndIndex >= 0 && headerEndIndex + 1 < lines.Length)
                {
                    var bodyLines = new string[lines.Length - headerEndIndex - 1];
                    Array.Copy(lines, headerEndIndex + 1, bodyLines, 0, bodyLines.Length);
                    request.Body = string.Join("\r\n", bodyLines);
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Failed to parse HTTP request: {ex.Message}");
            }

            return request;
        }

        private static void ParseQueryString(string queryString, Dictionary<string, string> parameters)
        {
            if (string.IsNullOrEmpty(queryString))
                return;

            var pairs = queryString.Split('&');
            foreach (var pair in pairs)
            {
                var equalIndex = pair.IndexOf('=');
                if (equalIndex > 0)
                {
                    var key = Uri.UnescapeDataString(pair.Substring(0, equalIndex));
                    var value = Uri.UnescapeDataString(pair.Substring(equalIndex + 1));
                    parameters[key] = value;
                }
            }
        }
    }
}
