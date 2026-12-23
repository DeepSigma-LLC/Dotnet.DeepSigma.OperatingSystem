using DeepSigma.OperatingSystem.Models;
using DeepSigma.OperatingSystem.Enums;

namespace DeepSigma.OperatingSystem.FileSystem;

/// <summary>
/// Engine to process ignore file text values and generate filters.
/// </summary>
public class FileSystemSelectionService
{
    private FileSystemFilterAccess FilterController { get; set; }
    private List<string> Filters { get; set; } = [];
    private FileSystemFilterCollection FilterCollection { get; set; } = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="FileSystemSelectionService"/> class.
    /// </summary>
    /// <param name="directory_path">Directory path of the ignore file.</param>
    /// <param name="file_name">Ignore file name.</param>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="DirectoryNotFoundException"></exception>
    public FileSystemSelectionService(string directory_path, string file_name)
    {
        if(string.IsNullOrWhiteSpace(directory_path))
        {
            throw new ArgumentException("Directory path cannot be null or empty.", nameof(directory_path));
        }

        if (string.IsNullOrWhiteSpace(file_name))
        {
            throw new ArgumentException("File name cannot be null or empty.", nameof(file_name));
        }

        if (!Directory.Exists(directory_path))
        {
            throw new DirectoryNotFoundException($"The specified directory does not exist: {directory_path}");
        }

        FilterController = new FileSystemFilterAccess(directory_path, file_name);
        Filters = FilterController.GetIgnoreFilters().ToList();
        SaveFilters();
    }

    /// <summary>
    /// Returns true if the given path matches at least one filter in the collection.
    /// </summary>
    /// <param name="path">The file or directory path to test.</param>
    public bool MatchesAnyFilter(string path)
    {
        return FilterCollection.Items.Any(filter => IsMatch(filter, path));
    }

    private static bool IsMatch(FileSystemFilterItem filter, string path)
    {
        string searchText = GetCleanedFilterText(filter.OriginalFilter);

        return (filter.StartsWithAnything, filter.EndsWithAnything) switch
        {
            (true, true) => path.Contains(searchText),   // *text*
            (true, false) => path.EndsWith(searchText),   // *text
            (false, true) => path.StartsWith(searchText), // text*
            (false, false) => path == searchText           // text
        };
    }

    /// <summary>
    /// Save the filters.
    /// </summary>
    /// <returns></returns>
    private void SaveFilters()
    {
        FileSystemFilterCollection results = new();
        foreach (string filter in Filters)
        {
            if (string.IsNullOrEmpty(filter)) continue;

            (bool IsDirectory, bool StartsWithAnything, bool EndsWithAnything, bool IsComment) = GetFilterInfo(filter);
            if (IsComment) continue;
            results.Items.Add(new FileSystemFilterItem(filter, IsDirectory ? FileSystemType.Directory : FileSystemType.File, StartsWithAnything, EndsWithAnything));
        }
        FilterCollection = results;
    }

    /// <summary>
    /// Removes special characters from the filter string.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    private static string GetCleanedFilterText(string filter)
    {
        return filter.Replace(@"\", null).Replace("*", null);
    }


    /// <summary>
    /// Gets the ignore filter info.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns>
    /// </returns>
    private static (bool IsDirectory, bool StartsWithAnything, bool EndsWithAnything, bool IsComment) GetFilterInfo(string filter)
    {
        bool IsComment = filter.Trim().StartsWith('#');
        bool IsDirectory = false;
        bool StartsWithAnything = false;
        bool EndsWithAnything = false;

        if (filter.StartsWith('\\'))
        {
            IsDirectory = true;
        }

        if (filter.StartsWith("\\*") || filter.StartsWith('*'))
        {
            StartsWithAnything = true;
        }

        if (filter.EndsWith('*'))
        {
            EndsWithAnything = true;
        }
        return (IsDirectory, StartsWithAnything, EndsWithAnything, IsComment);
    }
}
