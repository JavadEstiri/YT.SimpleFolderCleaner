namespace FolderCleaner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Path :");

            string path = Console.ReadLine();

            string imagesP = Path.Combine(path, "Images");
            Directory.CreateDirectory(imagesP);

            string videosP = Path.Combine(path, "Videos");
            Directory.CreateDirectory(videosP);

            string docsP = Path.Combine(path, "Docs");
            Directory.CreateDirectory(docsP);

            string musicsP = Path.Combine(path, "Musics");
            Directory.CreateDirectory(musicsP);

            string othersp = Path.Combine(path, "Others");
            Directory.CreateDirectory(othersp);

            foreach(var f in Directory.GetFiles(path))
            {
                string ext = Path.GetExtension(f).ToLower();
                string n = Path.GetFileName(f);

                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                    File.Move(f, Path.Combine(imagesP, n));
                else if (ext == ".mkv" || ext == ".mp4" )
                    File.Move(f, Path.Combine(videosP, n));
                else if (ext == ".mp3" )
                    File.Move(f, Path.Combine(musicsP, n));
                else if (ext == ".pdf" || ext == ".rar" || ext == ".zip" || ext == ".docx" || ext == ".xlsx")
                    File.Move(f, Path.Combine(docsP, n));
                else 
                    File.Move(f, Path.Combine(othersp, n));
            }
            Console.WriteLine("Done");
        }
    }
}
