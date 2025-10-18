using System;
using System.Text;

namespace XRAT.Server
{
    public class HttpGenerator
    {
        public static string GenerateResponse(int statusCode, string statusMessage, string contentType, string body)
        {
            var response = new StringBuilder();
            
            // Status line
            response.AppendLine($"HTTP/1.1 {statusCode} {statusMessage}");
            
            // Headers
            response.AppendLine($"Content-Type: {contentType}");
            response.AppendLine($"Content-Length: {Encoding.UTF8.GetByteCount(body)}");
            response.AppendLine("Connection: close");
            response.AppendLine("Server: XRat/2.0");
            response.AppendLine(); // Empty line before body
            
            // Body
            response.Append(body);
            
            return response.ToString();
        }

        public static string GenerateOkResponse(string body, string contentType = "application/json")
        {
            return GenerateResponse(200, "OK", contentType, body);
        }

        public static string GenerateErrorResponse(int statusCode, string message)
        {
            var errorBody = $"{{\"error\":\"{message}\"}}";
            return GenerateResponse(statusCode, GetStatusMessage(statusCode), "application/json", errorBody);
        }

        public static string GenerateNotFoundResponse()
        {
            return GenerateErrorResponse(404, "Not Found");
        }

        public static string GenerateBadRequestResponse(string message = "Bad Request")
        {
            return GenerateErrorResponse(400, message);
        }

        public static string GenerateInternalServerErrorResponse(string message = "Internal Server Error")
        {
            return GenerateErrorResponse(500, message);
        }

        private static string GetStatusMessage(int statusCode)
        {
            switch (statusCode)
            {
                case 200:
                    return "OK";
                case 400:
                    return "Bad Request";
                case 401:
                    return "Unauthorized";
                case 404:
                    return "Not Found";
                case 500:
                    return "Internal Server Error";
                default:
                    return "Unknown";
            }
        }
    }
}
