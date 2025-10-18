using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace XRAT.Server
{
    public class FileManager
    {
        private static readonly Lazy<FileManager> _instance = new Lazy<FileManager>(() => new FileManager());
        public static FileManager Instance => _instance.Value;

        private readonly string _baseUploadDir;
        private readonly string _baseDownloadDir;

        private FileManager()
        {
            _baseUploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            _baseDownloadDir = Path.Combine(Directory.GetCurrentDirectory(), "downloads");
            
            // 确保目录存在
            if (!Directory.Exists(_baseUploadDir))
            {
                Directory.CreateDirectory(_baseUploadDir);
            }
            
            if (!Directory.Exists(_baseDownloadDir))
            {
                Directory.CreateDirectory(_baseDownloadDir);
            }
        }

        public string GetClientUploadDir(string clientId)
        {
            var clientDir = Path.Combine(_baseUploadDir, clientId);
            if (!Directory.Exists(clientDir))
            {
                Directory.CreateDirectory(clientDir);
            }
            return clientDir;
        }

        public string GetClientDownloadDir(string clientId)
        {
            var clientDir = Path.Combine(_baseDownloadDir, clientId);
            if (!Directory.Exists(clientDir))
            {
                Directory.CreateDirectory(clientDir);
            }
            return clientDir;
        }

        public List<FileInfo> GetClientFiles(string clientId)
        {
            var uploadDir = GetClientUploadDir(clientId);
            var downloadDir = GetClientDownloadDir(clientId);
            
            var files = new List<FileInfo>();
            
            if (Directory.Exists(uploadDir))
            {
                files.AddRange(new DirectoryInfo(uploadDir).GetFiles());
            }
            
            if (Directory.Exists(downloadDir))
            {
                files.AddRange(new DirectoryInfo(downloadDir).GetFiles());
            }
            
            return files.OrderBy(f => f.Name).ToList();
        }

        public bool FileExists(string filePath)
        {
            return File.Exists(filePath);
        }

        public FileInfo GetFileInfo(string filePath)
        {
            return new FileInfo(filePath);
        }

        public bool DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error deleting file {filePath}: {ex.Message}");
                return false;
            }
        }

        public long GetTotalStorageUsed(string clientId)
        {
            var files = GetClientFiles(clientId);
            return files.Sum(f => f.Length);
        }

        public void CleanupOldFiles(string clientId, int maxAgeInDays = 30)
        {
            try
            {
                var files = GetClientFiles(clientId);
                var cutoffDate = DateTime.Now.AddDays(-maxAgeInDays);
                
                foreach (var file in files)
                {
                    if (file.CreationTime < cutoffDate)
                    {
                        DeleteFile(file.FullName);
                        Logger.Instance.Info($"Cleaned up old file: {file.Name}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error cleaning up files for client {clientId}: {ex.Message}");
            }
        }

        public string GetStorageInfo(string clientId)
        {
            var files = GetClientFiles(clientId);
            var totalSize = files.Sum(f => f.Length);
            var fileCount = files.Count;
            
            return $"Files: {fileCount}, Total Size: {FormatBytes(totalSize)}";
        }

        private string FormatBytes(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
            int counter = 0;
            decimal number = bytes;
            while (Math.Round(number / 1024) >= 1)
            {
                number = number / 1024;
                counter++;
            }
            return $"{number:n1} {suffixes[counter]}";
        }
    }
}

