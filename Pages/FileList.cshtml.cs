using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp.net_HomeWork10.Pages
{
    public class FileListModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public FileListModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public List<FileInfoModel> Files { get; set; } = new();

        public void OnGet()
        {
            var uploadsDir = Path.Combine(_environment.ContentRootPath, "uploads");
            
            if (Directory.Exists(uploadsDir))
            {
                var files = Directory.GetFiles(uploadsDir);
                
                foreach (var filePath in files)
                {
                    var fileInfo = new System.IO.FileInfo(filePath);
                    
                    Files.Add(new FileInfoModel
                    {
                        Name = fileInfo.Name,
                        Size = fileInfo.Length,
                        DateCreated = fileInfo.CreationTime,
                        SizeFormatted = FormatFileSize(fileInfo.Length)
                    });
                }
                
                // Sort by date created, newest first
                Files = Files.OrderByDescending(f => f.DateCreated).ToList();
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            
            return $"{len:0.##} {sizes[order]}";
        }
    }

    public class FileInfoModel
    {
        public string Name { get; set; } = string.Empty;
        public long Size { get; set; }
        public DateTime DateCreated { get; set; }
        public string SizeFormatted { get; set; } = string.Empty;
    }
}