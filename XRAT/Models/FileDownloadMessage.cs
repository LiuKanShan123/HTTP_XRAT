using System;

namespace XRAT.Server.Models
{
    public class FileDownloadMessage : BaseMessage
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public long FileSize { get; set; }
        public string FileData { get; set; } // Base64 encoded file data
        public int ChunkIndex { get; set; }
        public int TotalChunks { get; set; }
        public string CommandId { get; set; }
        public bool IsLastChunk { get; set; }

        public FileDownloadMessage()
        {
            MessageType = "file_download";
        }

        public override string Serialize()
        {
            return $"{MessageType}|{ClientId}|{FileName}|{FilePath}|{FileSize}|{FileData}|{ChunkIndex}|{TotalChunks}|{CommandId}|{IsLastChunk}";
        }

        public override void Deserialize(string data)
        {
            var parts = data.Split('|');
            if (parts.Length >= 10)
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
                if (bool.TryParse(parts[9], out var isLastChunk))
                    IsLastChunk = isLastChunk;
            }
        }
    }
}


