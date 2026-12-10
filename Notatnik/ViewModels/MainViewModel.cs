using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using Notatnik.Models;
using Notatnik.Services;

namespace Notatnik.ViewModels;

/// <summary>
/// Główny ViewModel aplikacji Notatnik-V2 zarządzający listą, formularzem i podglądem.
/// </summary>
public class MainViewModel : ViewModelBase
{
    public const string EmptyPreviewMessage = "Wybierz notatkę z listy, aby wyświetlić jej treść";

    private readonly INoteStorageService _storageService;
    private Note? _selectedNote;
    private string _newNoteTitle = string.Empty;
    private string _newNoteContent = string.Empty;
    private string? _errorMessage;
    private bool _isBusy;

    public MainViewModel(INoteStorageService? storageService = null)
    {
        _storageService = storageService ?? new MarkdownNoteStorageService();
        SaveNoteCommand = new RelayCommand(ExecuteSave, () => CanSave && !_isBusy);
    }

    public event EventHandler? RequestTitleFocus;

    public ObservableCollection<Note> Notes { get; } = new();

    public Note? SelectedNote
    {
        get => _selectedNote;
        set
        {
            if (SetProperty(ref _selectedNote, value))
            {
                OnPropertyChanged(nameof(HasSelectedNote));
                OnPropertyChanged(nameof(HasNoSelectedNote));
                OnPropertyChanged(nameof(PreviewTitle));
                OnPropertyChanged(nameof(PreviewDate));
                OnPropertyChanged(nameof(PreviewContent));
            }
        }
    }

    public bool HasSelectedNote => SelectedNote is not null;

    public bool HasNoSelectedNote => SelectedNote is null;

    public string PreviewTitle => SelectedNote?.Title ?? string.Empty;

    public string PreviewDate => SelectedNote?.FormattedDate ?? string.Empty;

    public string PreviewContent => SelectedNote?.Content ?? string.Empty;

    public string PreviewPlaceholder => EmptyPreviewMessage;

    public string NewNoteTitle
    {
        get => _newNoteTitle;
        set
        {
            var normalized = value ?? string.Empty;
            if (SetProperty(ref _newNoteTitle, normalized))
            {
                OnPropertyChanged(nameof(CanSave));
                ((RelayCommand)SaveNoteCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string NewNoteContent
    {
        get => _newNoteContent;
        set => SetProperty(ref _newNoteContent, value ?? string.Empty);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        protected set
        {
            if (SetProperty(ref _errorMessage, value))
            {
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public bool CanSave => !string.IsNullOrWhiteSpace(NewNoteTitle) && !_isBusy;

    public ICommand SaveNoteCommand { get; }

    public async Task LoadNotesAsync()
    {
        try
        {
            var loaded = await _storageService.ReadAllNotesAsync();
            Notes.Clear();
            foreach (Note note in loaded)
            {
                Notes.Add(note);
            }

            ErrorMessage = null;
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Brak uprawnień do odczytu pliku notatek.";
        }
        catch (IOException)
        {
            ErrorMessage = "Błąd wejścia/wyjścia podczas odczytu pliku notatek.";
        }
        catch (Exception)
        {
            ErrorMessage = "Wystąpił nieoczekiwany błąd podczas odczytu notatek.";
        }
    }

    public async Task SaveNoteAsync()
    {
        if (!CanSave)
        {
            return;
        }

        _isBusy = true;
        ((RelayCommand)SaveNoteCommand).RaiseCanExecuteChanged();

        try
        {
            Note note = BuildDraftNote();
            await _storageService.SaveNoteAsync(note);
            CompleteSuccessfulSave(note);
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Brak uprawnień do zapisu pliku notatek (plik może być tylko do odczytu).";
        }
        catch (DirectoryNotFoundException)
        {
            ErrorMessage = "Nie znaleziono katalogu docelowego pliku notatek.";
        }
        catch (IOException)
        {
            ErrorMessage = "Błąd wejścia/wyjścia podczas zapisu notatki na dysku.";
        }
        catch (Exception)
        {
            ErrorMessage = "Wystąpił nieoczekiwany błąd podczas zapisu notatki.";
        }
        finally
        {
            _isBusy = false;
            OnPropertyChanged(nameof(CanSave));
            ((RelayCommand)SaveNoteCommand).RaiseCanExecuteChanged();
        }
    }

    protected static string SanitizeTitle(string rawTitle)
    {
        return rawTitle
            .Replace("\r\n", " ")
            .Replace('\r', ' ')
            .Replace('\n', ' ')
            .Trim();
    }

    protected Note BuildDraftNote()
    {
        return new Note
        {
            Title = SanitizeTitle(NewNoteTitle),
            Content = NewNoteContent,
            CreatedAt = DateTime.Now
        };
    }

    protected void CompleteSuccessfulSave(Note note)
    {
        Notes.Insert(0, note);
        ErrorMessage = null;
        NewNoteTitle = string.Empty;
        NewNoteContent = string.Empty;
        RequestTitleFocus?.Invoke(this, EventArgs.Empty);
    }

    private async void ExecuteSave()
    {
        await SaveNoteAsync();
    }
}
