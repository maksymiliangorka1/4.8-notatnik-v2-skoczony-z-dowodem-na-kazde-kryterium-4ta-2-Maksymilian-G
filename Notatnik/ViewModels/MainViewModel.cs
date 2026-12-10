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
        SaveNoteCommand = new RelayCommand(ExecuteSaveStub, () => CanSave);
    }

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
            }
        }
    }

    public bool HasSelectedNote => SelectedNote is not null;

    public bool HasNoSelectedNote => SelectedNote is null;

    public string NewNoteTitle
    {
        get => _newNoteTitle;
        set
        {
            if (SetProperty(ref _newNoteTitle, value))
            {
                OnPropertyChanged(nameof(CanSave));
                ((RelayCommand)SaveNoteCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string NewNoteContent
    {
        get => _newNoteContent;
        set => SetProperty(ref _newNoteContent, value);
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

    private void ExecuteSaveStub()
    {
        // Pełna logika zapisu zostanie podpięta w zadaniach T03 i T05.
    }
}
