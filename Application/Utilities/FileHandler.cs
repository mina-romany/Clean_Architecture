using Microsoft.AspNetCore.Http;

namespace Application.Utilities
{
    public class FileHandler
    {
        public static async Task<string> Upload(IFormFile file, string uploadDir)
        {
            // Get the file's extension
            var fileExtension = Path.GetExtension(file.FileName);

            // Generate a new unique name using the current datetime
            var uniqueFileName = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}{fileExtension}";

            // Define the path where the file will be saved
            var path = Path.Combine(uploadDir);

            // Check if directory exists
            if (!Directory.Exists(path))
            {
                // Create directory
                Directory.CreateDirectory(path);
            }

            // Create the file path with the unique file name
            var filePath = Path.Combine(path, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return uniqueFileName;
        }

        public static void Delete(string path)
        {
            // Check if the file exists
            if (Exists(path))
                File.Delete(path);
        }

        public static bool Move(string fileName, string fromDir, string toDir)
        {
            if (Exists($"{fromDir}\\{fileName}") && !Exists($"{toDir}\\{fileName}"))
            {
                if (!Directory.Exists(toDir))
                    Directory.CreateDirectory(toDir);

                // To move a file or folder to a new location:
                File.Move($"{fromDir}\\{fileName}", $"{toDir}\\{fileName}");
                return true;
            }
            return false;
        }

        public static bool Exists(string path)
        {
            return File.Exists(path);
        }
    }
}
