namespace DriveScannerApp;

internal class Program
{
    private static void Main()
    {
        var scanner = new DriveScanner();
        string defaultFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads");

        Console.WriteLine("FOLDER IMAGE SCANNER");
        Console.WriteLine("====================");
        Console.WriteLine($"Enter a folder path, or press Enter to scan Downloads:");
        Console.WriteLine(defaultFolder);
        Console.Write("Folder: ");

        string folder = Console.ReadLine() ?? string.Empty;
        folder = string.IsNullOrWhiteSpace(folder) ? defaultFolder : folder.Trim().Trim('"');

        if (folder.Equals("Downloads", StringComparison.OrdinalIgnoreCase))
        {
            folder = defaultFolder;
        }
        else if (folder.Equals("Documents", StringComparison.OrdinalIgnoreCase))
        {
            folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }

        scanner.ScanFolder(folder);
        Console.WriteLine("\nScanning completed.");
    }
}
