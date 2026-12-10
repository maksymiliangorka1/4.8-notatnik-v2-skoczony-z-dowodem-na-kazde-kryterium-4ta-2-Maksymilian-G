using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Notatnik.Models;

namespace Notatnik.ViewModels;

/// <summary>
/// Główny ViewModel aplikacji Notatnik-V2 zarządzający listą, formularzem i podglądem.
/// </summary>
public class MainViewModel : ViewModelBase
{
    public const string EmptyPreviewMessage = "Wybierz notatkę z listy, aby wyświetlić jej treść";

    private Note? _selectedNote;
    private string _newNoteTitle = string.Empty;
    private string _newNoteContent = string.Empty;
    private string? _errorMessage;

    public MainViewModel()
    {
        SaveNoteCommand = new RelayCommand(ExecuteSaveInMemory, () => CanSave);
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

    public bool CanSave => !string.IsNullOrWhiteSpace(NewNoteTitle);

    public ICommand SaveNoteCommand { get; }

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

    private void ExecuteSaveInMemory()
    {
        if (!CanSave)
        {
            return;
        }

        // Tymczasowe dodanie w pamięci; zapis atomowy na dysk zostanie podpięty w T05.
        CompleteSuccessfulSave(BuildDraftNote());
    }
}
