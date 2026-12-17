using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Notatnik.Services;
using Notatnik.ViewModels;
using Xunit;

namespace Notatnik.Tests;

public sealed class NoteStorageAndViewModelTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _notesPath;

    public NoteStorageAndViewModelTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"NotatnikTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
        _notesPath = Path.Combine(_tempDir, "notatki.md");
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            foreach (string file in Directory.GetFiles(_tempDir))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }

            Directory.Delete(_tempDir, recursive: true);
        }
    }

    private MainViewModel CreateViewModel() => new(new MarkdownNoteStorageService(_notesPath));

    [Fact]
    public async Task K1_PolishCharacters_ArePreservedInFileAndReload()
    {
        MainViewModel vm = CreateViewModel();
        const string title1 = "Zażółć gęślą jaźń ZAŻÓŁĆ GĘŚLĄ JAŹŃ";
        const string body1 = "Pchnąć w tę łódź jeża lub ośm skrzyń fig";
        const string title2 = "Żółć, łąka i źdźbło";
        const string body2 = "Treść z polskimi literami: ą ć ę ł ń ó ś ź ż";

        vm.NewNoteTitle = title1;
        vm.NewNoteContent = body1;
        await vm.SaveNoteAsync();

        vm.NewNoteTitle = title2;
        vm.NewNoteContent = body2;
        await vm.SaveNoteAsync();

        string fileText = await File.ReadAllTextAsync(_notesPath, Encoding.UTF8);
        Assert.Contains(title1, fileText);
        Assert.Contains(body1, fileText);
        Assert.Contains(title2, fileText);
        Assert.Contains(body2, fileText);

        MainViewModel reloaded = CreateViewModel();
        await reloaded.LoadNotesAsync();
        Assert.Equal(2, reloaded.Notes.Count);
        Assert.Equal(title2, reloaded.Notes[0].Title);
        Assert.Equal(body2, reloaded.Notes[0].Content);
        Assert.Equal(title1, reloaded.Notes[1].Title);
        Assert.Equal(body1, reloaded.Notes[1].Content);
    }

    [Fact]
    public async Task K2_ListUpdatesImmediatelyNewestFirstAndFormResetsWithTitleFocus()
    {
        MainViewModel vm = CreateViewModel();
        int focusRequests = 0;
        vm.RequestTitleFocus += (_, _) => focusRequests++;

        vm.NewNoteTitle = "Pierwsza notatka";
        vm.NewNoteContent = "Treść 1";
        await vm.SaveNoteAsync();

        vm.NewNoteTitle = "Druga notatka";
        vm.NewNoteContent = "Treść 2";
        await vm.SaveNoteAsync();

        vm.NewNoteTitle = "Notatka z godziny 12:00";
        vm.NewNoteContent = "Treść 3";
        await vm.SaveNoteAsync();

        Assert.Equal(3, vm.Notes.Count);
        Assert.Equal("Notatka z godziny 12:00", vm.Notes[0].Title);
        Assert.Equal("Druga notatka", vm.Notes[1].Title);
        Assert.Equal("Pierwsza notatka", vm.Notes[2].Title);

        Assert.Equal(string.Empty, vm.NewNoteTitle);
        Assert.Equal(string.Empty, vm.NewNoteContent);
        Assert.False(vm.CanSave);
        Assert.Equal(3, focusRequests);
    }

    [Fact]
    public async Task K3_SavePreservesPreviousNotesAndHandlesReadOnlySafely()
    {
        MainViewModel vm = CreateViewModel();
        for (int i = 1; i <= 3; i++)
        {
            vm.NewNoteTitle = $"Notatka {i}";
            vm.NewNoteContent = $"Treść {i}";
            await vm.SaveNoteAsync();
        }

        vm.NewNoteTitle = "Czwarta notatka";
        vm.NewNoteContent = "Treść 4";
        await vm.SaveNoteAsync();

        string beforeReadOnly = await File.ReadAllTextAsync(_notesPath, Encoding.UTF8);
        int headerCount = Regex.Matches(beforeReadOnly, @"^## \d{4}-\d{2}-\d{2} \d{2}:\d{2} — ", RegexOptions.Multiline).Count;
        Assert.Equal(4, headerCount);

        File.SetAttributes(_notesPath, File.GetAttributes(_notesPath) | FileAttributes.ReadOnly);
        vm.NewNoteTitle = "Próba zapisu przy blokadzie";
        vm.NewNoteContent = "Nie powinna nadpisać pliku";
        await vm.SaveNoteAsync();

        Assert.True(vm.HasError);
        Assert.Contains("tylko do odczytu", vm.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(4, vm.Notes.Count);

        File.SetAttributes(_notesPath, FileAttributes.Normal);
        string afterReadOnly = await File.ReadAllTextAsync(_notesPath, Encoding.UTF8);
        Assert.Equal(beforeReadOnly, afterReadOnly);
    }

    [Fact]
    public async Task K4_EmptyOrWhitespaceTitleBlocksSavingAndDoesNotTouchDisk()
    {
        MainViewModel vm = CreateViewModel();

        vm.NewNoteTitle = string.Empty;
        vm.NewNoteContent = "Przykładowy tekst";
        Assert.False(vm.CanSave);
        Assert.False(vm.SaveNoteCommand.CanExecute(null));
        await vm.SaveNoteAsync();
        Assert.False(File.Exists(_notesPath));
        Assert.Empty(vm.Notes);

        vm.NewNoteTitle = "   \t  ";
        Assert.False(vm.CanSave);
        Assert.False(vm.SaveNoteCommand.CanExecute(null));
        await vm.SaveNoteAsync();
        Assert.False(File.Exists(_notesPath));
        Assert.Empty(vm.Notes);

        vm.NewNoteTitle = "A";
        Assert.True(vm.CanSave);
        Assert.True(vm.SaveNoteCommand.CanExecute(null));
    }

    [Fact]
    public async Task K5_NotesAndMarkdownHeadingsInBodyPersistAcrossRestart()
    {
        MainViewModel firstSession = CreateViewModel();
        firstSession.NewNoteTitle = "Notatka z podtytułem";
        firstSession.NewNoteContent = "Wstęp\n\n## Podtytuł wewnątrz treści\nDalszy ciąg";
        await firstSession.SaveNoteAsync();

        firstSession.NewNoteTitle = "Nowsza notatka";
        firstSession.NewNoteContent = string.Empty;
        await firstSession.SaveNoteAsync();

        MainViewModel secondSession = CreateViewModel();
        await secondSession.LoadNotesAsync();

        Assert.Equal(2, secondSession.Notes.Count);
        Assert.Equal("Nowsza notatka", secondSession.Notes[0].Title);
        Assert.Equal(string.Empty, secondSession.Notes[0].Content);
        Assert.Equal("Notatka z podtytułem", secondSession.Notes[1].Title);
        Assert.Equal(
            $"Wstęp{Environment.NewLine}{Environment.NewLine}## Podtytuł wewnątrz treści{Environment.NewLine}Dalszy ciąg",
            secondSession.Notes[1].Content);
    }

    [Fact]
    public async Task K6_PreviewDisplaysSelectedNoteAndProtectsDraftInput()
    {
        MainViewModel vm = CreateViewModel();
        Assert.True(vm.HasNoSelectedNote);
        Assert.False(vm.HasSelectedNote);
        Assert.Equal("Wybierz notatkę z listy, aby wyświetlić jej treść", vm.PreviewPlaceholder);

        vm.NewNoteTitle = "Pierwsza";
        vm.NewNoteContent = "Treść pierwszej";
        await vm.SaveNoteAsync();

        vm.NewNoteTitle = "Druga";
        vm.NewNoteContent = "Treść drugiej";
        await vm.SaveNoteAsync();

        vm.NewNoteTitle = "Mój szkic";
        vm.NewNoteContent = "Robocza treść szkicu";

        vm.SelectedNote = vm.Notes[1];

        Assert.True(vm.HasSelectedNote);
        Assert.False(vm.HasNoSelectedNote);
        Assert.Equal("Pierwsza", vm.PreviewTitle);
        Assert.Equal("Treść pierwszej", vm.PreviewContent);
        Assert.Equal("Mój szkic", vm.NewNoteTitle);
        Assert.Equal("Robocza treść szkicu", vm.NewNoteContent);
    }

    [Fact]
    public async Task K7_MissingFileStartsCleanlyWithoutErrorAndCreatesFileOnFirstSave()
    {
        Assert.False(File.Exists(_notesPath));

        MainViewModel vm = CreateViewModel();
        await vm.LoadNotesAsync();

        Assert.Empty(vm.Notes);
        Assert.False(vm.HasError);
        Assert.Null(vm.ErrorMessage);
        Assert.False(File.Exists(_notesPath));

        vm.NewNoteTitle = "Pierwszy zapis";
        vm.NewNoteContent = "Utworzenie pliku notatek";
        await vm.SaveNoteAsync();

        Assert.True(File.Exists(_notesPath));
        Assert.Single(vm.Notes);
    }

    [Fact]
    public async Task Spec65_PastedNewlinesInTitleAreNormalizedToSingleLineHeader()
    {
        MainViewModel vm = CreateViewModel();
        vm.NewNoteTitle = "  Pierwsza linia\r\nDruga linia  ";
        vm.NewNoteContent = "Treść";
        await vm.SaveNoteAsync();

        Assert.Single(vm.Notes);
        Assert.Equal("Pierwsza linia Druga linia", vm.Notes[0].Title);

        MainViewModel reloaded = CreateViewModel();
        await reloaded.LoadNotesAsync();
        Assert.Single(reloaded.Notes);
        Assert.Equal("Pierwsza linia Druga linia", reloaded.Notes[0].Title);
    }
}
