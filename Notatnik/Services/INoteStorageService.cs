using System.Collections.Generic;
using System.Threading.Tasks;
using Notatnik.Models;

namespace Notatnik.Services;

/// <summary>
/// Kontrakt serwisu odpowiedzialnego za trwały odczyt i bezpieczny zapis notatek.
/// </summary>
public interface INoteStorageService
{
    /// <summary>
    /// Wczytuje wszystkie notatki z lokalnego pliku danych w kolejności od najnowszej.
    /// </summary>
    Task<IReadOnlyList<Note>> ReadAllNotesAsync();

    /// <summary>
    /// Bezpiecznie zapisuje nową notatkę na początku lokalnego pliku danych.
    /// </summary>
    Task SaveNoteAsync(Note note);
}
