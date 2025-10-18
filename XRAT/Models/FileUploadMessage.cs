using System;

namespace XRAT.Server.Models
{
    public class FileUploadMessage : BaseMessage
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public long FileSize { get; set; }
        public string FileData { get; set; } // Base64 encoded file data
        public int ChunkIndex { get; set; }
        public int TotalChunks { get; set; }
        public string CommandId { get; set; }

        public FileUploadMessage()
        {
            MessageType = "file_upload";
        }

        public override string Serialize()
        {
            return $"{MessageType}|{ClientId}|{FileName}|{FilePath}|{FileSize}|{FileData}|{ChunkIndex}|{TotalChunks}|{CommandId}";
        }

        public override void Deserialize(string data)
        {
            var parts = data.Split('|');
            if (parts.Length >= 9)
            {
                MessageType = parts[0];
                ClientId = parts[1];
                FileName = parts[2];
                FilePath = parts[3];
                if (long.TryParse(parts[4], out var fileSize))
                    FileSize = fileSize;
                FileData = parts[5];
                if (int.TryParse(parts[6], out var chunkIndex))
                    ChunkIndex = chunkIndex;
                if (int.TryParse(parts[7], out var totalChunks))
                    TotalChunks = totalChunks;
                CommandId = parts[8];
            }
        }
    }
}


