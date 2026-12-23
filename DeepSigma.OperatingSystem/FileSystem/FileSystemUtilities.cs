
namespace DeepSigma.OperatingSystem.FileSystem;

/// <summary>
/// Provides utility operations for managing file system entries.
/// </summary>
/// <remarks>No action is taken if the specified directory does not exist.</remarks>
public static class FileSystemUtilities
{
    /// <summary>
    /// Deletes a directory and all of its files and subdirectories, including read-only files.
    /// </summary>
    /// <remarks>No action is taken if the specified directory does not exist.</remarks>
    /// <param name="directory_path">The path of the directory to delete.</param>
    public static void ForceDeleteAllFilesAndDirectoriesRecursively(string directory_path)
    {
        if (Directory.Exists(directory_path))
        {
            // Remove read-only attributes
            foreach (string file in Directory.GetFiles(directory_path, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }

            Directory.Delete(directory_path, recursive: true);
        }
    }
}
