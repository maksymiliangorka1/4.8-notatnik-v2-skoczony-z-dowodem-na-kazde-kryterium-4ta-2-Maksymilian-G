using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Notatnik.Models;

namespace Notatnik.Services;

/// <summary>
/// Serwis przechowujący notatki w jednym pliku Markdown (notatki.md) z kodowaniem UTF-8 i zapisem atomowym.
/// </summary>
public sealed class MarkdownNoteStorageService : INoteStorageService
{
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
    private static readonly Regex HeaderRegex = new(@"^## (\d{4}-\d{2}-\d{2} \d{2}:\d{2}) — (.+)$", RegexOptions.Compiled);
    private readonly string _filePath;

    public MarkdownNoteStorageService(string? filePath = null)
    {
        _filePath = string.IsNullOrWhiteSpace(filePath)
            ? Path.Combine(Directory.GetCurrentDirectory(), "notatki.md")
            : filePath;
    }

    public string FilePath => _filePath;

    public async Task<IReadOnlyList<Note>> ReadAllNotesAsync()
    {
        if (!File.Exists(_filePath))
        {
            return Array.Empty<Note>();
        }

        string raw = await File.ReadAllTextAsync(_filePath, Utf8NoBom).ConfigureAwait(false);
        if (string.IsNullOrEmpty(raw))
        {
            return Array.Empty<Note>();
        }

        return ParseNotes(raw);
    }

    private static IReadOnlyList<Note> ParseNotes(string raw)
    {
        string normalized = raw.Replace("\r\n", "\n").Replace('\r', '\n');
        string[] lines = normalized.Split('\n');

        var headers = new List<(int LineIndex, DateTime CreatedAt, string Title)>();
        for (int i = 0; i < lines.Length; i++)
        {
            if (TryParseHeader(lines[i], out DateTime createdAt, out string title))
            {
                headers.Add((i, createdAt, title));
            }
        }

        var parsed = new List<(Note Note, int Order)>(headers.Count);
        for (int k = 0; k < headers.Count; k++)
        {
            int startLine = headers[k].LineIndex;
            int endLine = k + 1 < headers.Count ? headers[k + 1].LineIndex : lines.Length;

            int sliceStart = startLine + 1;
            if (sliceStart < endLine && lines[sliceStart].Length == 0)
            {
                sliceStart++;
            }

            int sliceEnd = endLine;
            if (sliceEnd > sliceStart && lines[sliceEnd - 1].Length == 0)
            {
                sliceEnd--;
            }

            string content = sliceEnd > sliceStart
                ? string.Join(Environment.NewLine, lines, sliceStart, sliceEnd - sliceStart)
                : string.Empty;

            parsed.Add((new Note
            {
                Title = headers[k].Title,
                Content = content,
                CreatedAt = headers[k].CreatedAt
            }, k));
        }

        return parsed
            .OrderByDescending(item => item.Note.CreatedAt)
            .ThenBy(item => item.Order)
            .Select(item => item.Note)
            .ToList();
    }

    private static bool TryParseHeader(string line, out DateTime createdAt, out string title)
    {
        createdAt = default;
        title = string.Empty;

        Match match = HeaderRegex.Match(line);
        if (!match.Success)
        {
            return false;
        }

        if (!DateTime.TryParseExact(
                match.Groups[1].Value,
                "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out createdAt))
        {
            return false;
        }

        title = match.Groups[2].Value;
        return true;
    }

    public async Task SaveNoteAsync(Note note)
    {
        ArgumentNullException.ThrowIfNull(note);

        if (File.Exists(_filePath) && (File.GetAttributes(_filePath) & FileAttributes.ReadOnly) != 0)
        {
            throw new UnauthorizedAccessException("Plik notatek jest oznaczony jako tylko do odczytu.");
        }

        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string existingContent = File.Exists(_filePath)
            ? await File.ReadAllTextAsync(_filePath, Utf8NoBom).ConfigureAwait(false)
            : string.Empty;

        string newEntry = FormatEntry(note);
        string updatedContent = string.IsNullOrWhiteSpace(existingContent)
            ? newEntry + Environment.NewLine
            : newEntry + Environment.NewLine + Environment.NewLine + existingContent.TrimStart('\r', '\n');

        await WriteAtomicAsync(updatedContent).ConfigureAwait(false);
    }

    private static string FormatEntry(Note note)
    {
        string normalizedBody = (note.Content ?? string.Empty)
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Replace("\n", Environment.NewLine);

        return string.IsNullOrEmpty(normalizedBody)
            ? note.FormatHeader()
            : note.FormatHeader() + Environment.NewLine + Environment.NewLine + normalizedBody;
    }

    private async Task WriteAtomicAsync(string content)
    {
        string directory = Path.GetDirectoryName(_filePath) ?? Directory.GetCurrentDirectory();
        string tempPath = Path.Combine(directory, $".notatki.{Guid.NewGuid():N}.tmp");

        try
        {
            byte[] bytes = Utf8NoBom.GetBytes(content);
            await using (var fs = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
            {
                await fs.WriteAsync(bytes).ConfigureAwait(false);
                await fs.FlushAsync().ConfigureAwait(false);
            }

            if (File.Exists(_filePath))
            {
                File.Replace(tempPath, _filePath, destinationBackupFileName: null);
            }
            else
            {
                File.Move(tempPath, _filePath);
            }
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                try
                {
                    File.Delete(tempPath);
                }
                catch
                {
                    // Ignorujemy błąd sprzątania pliku tymczasowego, aby nie zasłonić pierwotnego wyjątku I/O.
                }
            }
        }
    }
}
