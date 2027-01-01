using Razor.Templating.Core;
using System.Reflection;

namespace CommunityFabs.NET.Generator;

public static class Utils
{
    public static string GetProjectRoot()
    {
        string appName = Assembly.GetExecutingAssembly().GetName().Name ?? string.Empty;
        var dir = new DirectoryInfo(Environment.CurrentDirectory);
        while (dir != null && dir.Name != appName)
        {
            dir = Directory.GetParent(dir.FullName);
        }
        if (dir == null)
        {
            throw new InvalidOperationException($"Could not find the project root directory for {appName}.");
        }
        return dir.FullName;
    }

    /// <summary>
    /// Deletes every file matching <paramref name="searchPattern"/> under <paramref name="path"/>,
    /// recursively. Only ever called on a directory the generator owns outright, so the wipe is
    /// safe by containment rather than by convention.
    /// </summary>
    public static void RecursiveDelete(string path, string searchPattern)
    {
        // Nothing to clean on the first run, and a missing directory is not an error.
        if (!Directory.Exists(path))
        {
            return;
        }

        foreach (var file in Directory.GetFiles(path, searchPattern, SearchOption.AllDirectories))
        {
            File.Delete(file);
        }
    }

    public static async Task RenderToFile<T>(string filePath, string templatePath, T model) where T : class
    {
        if (string.IsNullOrEmpty(filePath))
        {
            throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));
        }
        if (string.IsNullOrEmpty(templatePath))
        {
            throw new ArgumentException("Template path cannot be null or empty.", nameof(templatePath));
        }

        // Rendered output can land in a subdirectory that an earlier wipe just emptied,
        // or that does not exist yet on a fresh clone.
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath))!);

        var renderedContent = await RazorTemplateEngine.RenderAsync(templatePath, model);
        await File.WriteAllTextAsync(filePath, renderedContent.Replace("\r\n", "\n"));
    }
}
