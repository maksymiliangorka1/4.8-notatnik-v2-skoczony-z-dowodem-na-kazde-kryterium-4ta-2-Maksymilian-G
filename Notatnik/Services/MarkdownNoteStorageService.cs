using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Notatnik.Models;

namespace Notatnik.Services;

/// <summary>
/// Serwis przechowujący notatki w jednym pliku Markdown (notatki.md) z kodowaniem UTF-8 i zapisem atomowym.
/// </summary>
public sealed class MarkdownNoteStorageService : INoteStorageService
{
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
    private readonly string _filePath;

    public MarkdownNoteStorageService(string? filePath = null)
    {
        _filePath = string.IsNullOrWhiteSpace(filePath)
            ? Path.Combine(Directory.GetCurrentDirectory(), "notatki.md")
            : filePath;
    }

    public string FilePath => _filePath;

    public Task<IReadOnlyList<Note>> ReadAllNotesAsync()
    {
        // Pełna implementacja odczytu i parsera zostanie dodana w zadaniu T06.
        IReadOnlyList<Note> empty = Array.Empty<Note>();
        return Task.FromResult(empty);
    }

    public async Task SaveNoteAsync(Note note)
    {
        ArgumentNullException.ThrowIfNull(note);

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
