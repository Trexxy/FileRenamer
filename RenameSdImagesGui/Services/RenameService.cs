using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using RenameSdImagesGui.Models;

namespace RenameSdImagesGui.Services;

public record RenameResult(int FilesRenamed, int FilesSkipped);

public class RenameService
{
    private static readonly Regex FilePattern =
        new(@"-(\d+)\.(png|jpg)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public RenameResult RenameFiles(
        string directoryPath,
        SortOrder sortOrder,
        bool dupeCheck,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var files = Directory.EnumerateFiles(directoryPath)
            .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        files = sortOrder switch
        {
            SortOrder.Random => files.OrderBy(_ => Random.Shared.Next()).ToArray(),
            SortOrder.CreationDate => files.OrderBy(f => File.GetCreationTime(f)).ToArray(),
            _ => files
        };

        var hashToFile = new Dictionary<string, string>();
        var duplicateCounts = new Dictionary<string, int>();
        var count = 0;
        var filesRenamed = 0;
        var filesSkipped = 0;

        foreach (var filePath in files)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var fileName = Path.GetFileName(filePath);
            var directory = Path.GetDirectoryName(filePath)!;

            var match = FilePattern.Match(fileName);
            if (!match.Success)
            {
                progress?.Report($"Skipping '{fileName}': no numerical suffix found.");
                filesSkipped++;
                continue;
            }

            var numericalString = $"-{match.Groups[1].Value}";
            var extension = $".{match.Groups[2].Value}";

            string newPrefix;
            if (dupeCheck)
            {
                string fileHash;
                try
                {
                    using var stream = File.OpenRead(filePath);
                    fileHash = Convert.ToHexString(SHA256.HashData(stream));
                }
                catch (Exception ex)
                {
                    progress?.Report($"Error hashing '{fileName}': {ex.Message}");
                    filesSkipped++;
                    continue;
                }

                if (hashToFile.ContainsKey(fileHash))
                {
                    duplicateCounts.TryAdd(fileHash, 0);
                    duplicateCounts[fileHash]++;
                    newPrefix = $"dupe{duplicateCounts[fileHash]:D3}";
                }
                else
                {
                    hashToFile[fileHash] = filePath;
                    count++;
                    newPrefix = count.ToString("D5");
                }
            }
            else
            {
                count++;
                newPrefix = count.ToString("D5");
            }

            var randomChars = GenerateRandomAlphanumeric(2);
            var newFileName = $"{newPrefix}-{randomChars}{numericalString}{extension}";
            var newFilePath = Path.Combine(directory, newFileName);

            try
            {
                File.Move(filePath, newFilePath);
                filesRenamed++;
                progress?.Report($"{fileName}  →  {newFileName}");
            }
            catch (Exception ex)
            {
                progress?.Report($"Error renaming '{fileName}': {ex.Message}");
                filesSkipped++;
            }
        }

        return new RenameResult(filesRenamed, filesSkipped);
    }

    private static string GenerateRandomAlphanumeric(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
        var result = new char[length];
        for (var i = 0; i < length; i++)
            result[i] = chars[Random.Shared.Next(chars.Length)];
        return new string(result);
    }
}
