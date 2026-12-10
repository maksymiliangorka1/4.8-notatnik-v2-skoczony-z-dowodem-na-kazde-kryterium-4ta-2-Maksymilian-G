using System;
using System.Globalization;

namespace Notatnik.Models;

/// <summary>
/// Reprezentuje pojedynczą notatkę tekstową przechowywaną w pliku Markdown.
/// </summary>
public sealed class Note
{
    /// <summary>
    /// Tytuł notatki.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Treść notatki w czystym tekście.
    /// </summary>
    public string Content { get; init; } = string.Empty;

    /// <summary>
    /// Data i godzina utworzenia notatki.
    /// </summary>
    public DateTime CreatedAt { get; init; } = DateTime.Now;

    /// <summary>
    /// Sformatowana data utworzenia (YYYY-MM-DD HH:mm).
    /// </summary>
    public string FormattedDate => CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    /// <summary>
    /// Zwraca ustandaryzowany nagłówek Markdown drugiego stopnia dla wpisu.
    /// </summary>
    public string FormatHeader() => $"## {FormattedDate} — {Title}";
}
