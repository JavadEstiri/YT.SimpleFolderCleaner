using System.Threading.Tasks;

namespace FolderCleaner
{
    internal class Program
    {
        private static readonly IReadOnlyDictionary<string, string> fileCategories = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "Images",
            [".jpeg"] = "Images",
            [".png"] = "Images",
            [".gif"] = "Images",
            [".mp4"] = "Videos",
            [".mkv"] = "Videos",
            [".avi"] = "Videos",
            [".wmv"] = "Videos",
            [".docx"] = "Docs",
            [".xlsx"] = "Docs",
            [".pdf"] = "Docs",
            [".zip"] = "Docs",
            [".rar"] = "Docs",
            [".tiff"] = "Docs"
        };

        static async Task Main(string[] args)
        {
            Console.WriteLine("Enter Path :");

            string path = Console.ReadLine();
            if (!IsPathValid(path)) return;

            await OrganizerAsync(path);

            Console.WriteLine("Done");
        }


        private static bool IsPathValid(string path)
        {
            if (String.IsNullOrWhiteSpace(path)) return false;
            if (Directory.Exists(path)) return true;

            return false;
        }

        private static async Task OrganizerAsync(string path)
        {
            try
            {
                var files = Directory.GetFiles(path);
                var moveTasks = new List<Task>();

                foreach (var file in files)
                {
                    string fileName = Path.GetFileName(file);
                    string extension = Path.GetExtension(file);
                    string category = FindCategory(extension);

                    string targetDirectory = Path.Combine(path, category);
                    if (!Directory.Exists(targetDirectory))
                        Directory.CreateDirectory(targetDirectory);

                    string targetFilePath = Path.Combine(targetDirectory, fileName);
                    if (File.Exists(targetFilePath))
                    {
                        Console.WriteLine($"{fileName} already exists .\n");
                        continue;
                    }

                    moveTasks.Add(MoveFiles(file, targetFilePath));

                }

                await Task.WhenAll(moveTasks);
            }
            catch (Exception)
            {

                throw;
            }
        }

        private static string FindCategory(string ext)
        {
            if (string.IsNullOrEmpty(ext))
                return "Other";

            return fileCategories.TryGetValue(ext, out string category) ? category : "Other";
        }

        private static async Task MoveFiles(string sourcePath, string destPath)
        {
            try
            {
                using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.None, 4096, FileOptions.Asynchronous))
                using (FileStream destStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.Asynchronous))
                {
                    await sourceStream.CopyToAsync(destStream);
                }

                    
                File.Delete(sourcePath);

                Console.WriteLine($"{Path.GetFileName(sourcePath)} Moved");
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
