
using System;
using System.IO;

namespace DriveScannerApp
{
    public class DriveScanner
    {
        // Scan only the folder selected by the user.
        public void ScanFolder(string path)
        {
            if (!Directory.Exists(path))
            {
                Console.WriteLine($"Folder does not exist: {path}");
                return;
            }

            Console.WriteLine($"\nScanning folder: {path}");
            GetDirectories(path);
        }

        // Recursively scan directories and subdirectories
        public void GetDirectories(string path)
        {
            try
            {
                Console.WriteLine("\nDirectory: " + path);

                // Get all files from current directory
                GetImageFiles(path);

                // Get all subdirectories
                string[] directories = Directory.GetDirectories(path);

                foreach (string directory in directories)
                {
                    // Avoid following symbolic links/junctions back into an already
                    // visited part of the file system.
                    if ((File.GetAttributes(directory) & FileAttributes.ReparsePoint) != 0)
                    {
                        continue;
                    }

                    GetDirectories(directory);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Access Denied: " + path);
            }
            catch (IOException)
            {
                Console.WriteLine("Unable to access: " + path);
            }
        }

        // Display only JPEG and PNG files
        public void GetImageFiles(string path)
        {
            try
            {
                string[] files = Directory.GetFiles(path);

                foreach (string file in files)
                {
                    string extension = Path.GetExtension(file);

                    if (extension.Equals(".jpg",
                        StringComparison.OrdinalIgnoreCase) ||
                        extension.Equals(".jpeg",
                        StringComparison.OrdinalIgnoreCase) ||
                        extension.Equals(".png",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Image File: " + file);
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Cannot access files in: " + path);
            }
            catch (IOException)
            {
                Console.WriteLine("Unable to read files in: " + path);
            }
        }
    }
}
