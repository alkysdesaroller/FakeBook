using Microsoft.AspNetCore.Http;

namespace FakeBook.Application.Helpers;

public static class FileHelper
{
     public static async Task<string> UploadFileAsync(IFormFile file, string folder, string currentFilePath = null!)
        {
            if (file == null! || file.Length == 0)
                return currentFilePath;

            // Eliminar archivo anterior si existe
            if (!string.IsNullOrEmpty(currentFilePath))
            {
                DeleteFile(currentFilePath);
            }

            // Crear carpeta si no existe
            string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", folder);
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            // Generar nombre único
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadPath, fileName);

            // Guardar archivo
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{folder}/{fileName}";
        }

        public static void DeleteFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return;

            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.TrimStart('/'));
            
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public static bool IsValidImage(IFormFile file)
        {
            if (file == null!)
                return false;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            
            return allowedExtensions.Contains(extension);
        }

        public static bool IsValidImageSize(IFormFile file, int maxSizeInMb = 5)
        {
            if (file == null!)
                return false;

            long maxSizeInBytes = maxSizeInMb * 1024 * 1024;
            return file.Length <= maxSizeInBytes;
        }
    }
