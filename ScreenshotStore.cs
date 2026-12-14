using System.Drawing.Imaging;

namespace SnippetTool;

/// <summary>
///  Reads and writes screenshots in the same folder the Windows Snipping Tool uses
///  (Pictures\Screenshots) and keeps them ordered oldest to newest.
/// </summary>
internal sealed class ScreenshotStore
{
    private static readonly string[] Extensions = [".png", ".jpg", ".jpeg", ".bmp", ".gif"];

    public string Folder { get; }

    public List<string> Files { get; private set; } = [];

    public ScreenshotStore()
    {
        var pictures = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        if (string.IsNullOrEmpty(pictures))
            pictures = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Pictures");
        Folder = Path.Combine(pictures, "Screenshots");
        Directory.CreateDirectory(Folder);
    }

    public void Refresh()
    {
        Files = Directory.EnumerateFiles(Folder)
            .Where(f => Extensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
            .Select(f => new FileInfo(f))
            .OrderBy(f => f.LastWriteTimeUtc)
            .ThenBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
            .Select(f => f.FullName)
            .ToList();
    }

    public string Save(Image image)
    {
        // Same naming pattern as the Snipping Tool, e.g. "Screenshot 2026-12-13 160907.png".
        var baseName = $"Screenshot {DateTime.Now:yyyy-MM-dd HHmmss}";
        var path = Path.Combine(Folder, baseName + ".png");
        for (var i = 1; File.Exists(path); i++)
            path = Path.Combine(Folder, $"{baseName} ({i}).png");

        image.Save(path, ImageFormat.Png);
        Refresh();
        return path;
    }

    /// <summary>Loads an image without keeping the file locked.</summary>
    public static Image Load(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var img = Image.FromStream(stream);
        return new Bitmap(img);
    }
}
