using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp.net_HomeWork10.Pages
{
    public class UploadModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public UploadModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public IFormFileCollection? Files { get; set; }

        public string? UploadMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostUploadAsync()
        {
            if (Files == null || Files.Count == 0)
            {
                ErrorMessage = "Please select at least one file to upload.";
                return Page();
            }

            // Validate number of files (max 5)
            if (Files.Count > 5)
            {
                ErrorMessage = "You can upload a maximum of 5 files at once.";
                return Page();
            }

            // Create uploads directory if it doesn't exist
            var uploadsDir = Path.Combine(_environment.ContentRootPath, "uploads");
            if (!Directory.Exists(uploadsDir))
            {
                Directory.CreateDirectory(uploadsDir);
            }

            var uploadedFiles = new List<string>();

            foreach (var file in Files)
            {
                if (file.Length <= 0) continue;

                // Validate file size (max 10 MB)
                if (file.Length > 10 * 1024 * 1024) // 10 MB
                {
                    ErrorMessage = $"File '{file.FileName}' exceeds the maximum size of 10 MB.";
                    return Page();
                }

                // Validate file extension
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".txt", ".doc", ".docx" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ErrorMessage = $"File type '{fileExtension}' is not allowed. Allowed types: {string.Join(", ", allowedExtensions)}";
                    return Page();
                }

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsDir, fileName);

                // Save the file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                uploadedFiles.Add(fileName);
            }

            UploadMessage = $"Successfully uploaded {uploadedFiles.Count} file(s): {string.Join(", ", uploadedFiles.Select(f => $"'{f}'"))}";
            return Page();
        }
    }
}