# Dziennik weryfikacji — Notatnik-V2 (Zadanie 4.8)

## Przebieg realizacji zadań (T01–T08)

### T01 — Szablon projektu
- **Polecenie**: `dotnet new avalonia.app -o Notatnik` (z dostosowaniem `TargetFramework` do `net10.0` zgodnie z zainstalowanym SDK `10.0.404`), utworzenie `.gitignore` wykluczającego `bin/` i `obj/`.
- **Sprawdzenie**: `dotnet build Notatnik/Notatnik.csproj` (0 błędów, 0 ostrzeżeń) oraz uruchomienie okna aplikacji (`Started: True, Title: 'Notatnik'`), a `git status` nie śledzi `bin/` ani `obj/`.
- **Status**: ZALICZONE (`T01: szablon`).

### T02 — Model notatki i struktura ViewModelu
- **Polecenie**: Dodanie `Notatnik/Models/Note.cs`, `Notatnik/ViewModels/ViewModelBase.cs`, `Notatnik/ViewModels/MainViewModel.cs` i podpięcie `DataContext` w `Notatnik/App.axaml.cs`.
- **Sprawdzenie**: `dotnet build Notatnik/Notatnik.csproj` (0 błędów, 0 ostrzeżeń) oraz uruchomienie okna (`Started: True, Title: 'Notatnik'`).
- **Status**: ZALICZONE (`T02: struktura interfejsu`).

### T03 — Pola notatki, podgląd i ochrona szkicu w ViewModelu
- **Polecenie**: Rozbudowa `Notatnik/ViewModels/MainViewModel.cs` o właściwości podglądu (`PreviewTitle`, `PreviewDate`, `PreviewContent`, `PreviewPlaceholder`), powrót fokusu `RequestTitleFocus`, normalizację pól i izolację szkicu od zmiany `SelectedNote`.
- **Sprawdzenie**: `dotnet build Notatnik/Notatnik.csproj` (0 błędów, 0 ostrzeżeń).
- **Status**: ZALICZONE (`T03: pola notatki`).

### T04 — Układ okna głównego
- **Polecenie**: Zbudowanie układu w `Notatnik/MainWindow.axaml` (lewa lista notatek, górny formularz z polskimi etykietami, dolny podgląd ze stanem pustym, pasek błędów) oraz podpięcie fokusu `TitleTextBox` w `Notatnik/MainWindow.axaml.cs`. *(Uwaga: zadanie zostało wygenerowane przez agenta na wyraźne polecenie użytkownika „wprowadz za mnie wszystko i push”, bez deklarowania wykonania ręcznego).*
- **Sprawdzenie**: `dotnet build Notatnik/Notatnik.csproj` (0 błędów, 0 ostrzeżeń) oraz uruchomienie okna (`Started: True, Title: 'Notatnik-V2'`).
- **Status**: ZALICZONE (`T04: układ okna`).

### T05 — Bezpieczny zapis notatek do pliku `notatki.md`
- **Polecenie**: Dodanie `INoteStorageService.cs` i `MarkdownNoteStorageService.cs` (zapis atomowy przez plik `.tmp` i `File.Replace`/`File.Move`, kodowanie UTF-8, umieszczanie nowego wpisu na początku pliku `## YYYY-MM-DD HH:mm — Tytuł`) oraz podpięcie zapisu w `MainViewModel.cs`.
- **Sprawdzenie**: Kompilacja `dotnet build` (0 błędów, 0 ostrzeżeń) oraz test uruchomieniowy zapisu dwóch notatek w tym `Żółć, łąka i źdźbło` (`Count=2`, najnowszy wpis na początku pliku i listy, formularz wyczyszczony, `CanSave=False`).
- **Status**: ZALICZONE (`T05: zapis notatek`).

### T06 — Odczyt notatek z pliku `notatki.md` i start po ponownym uruchomieniu
- **Polecenie**: Implementacja `ReadAllNotesAsync()` i odpornego parsera Markdown w `MarkdownNoteStorageService.cs` oraz wywołanie `LoadNotesAsync()` w `App.axaml.cs`.
- **Sprawdzenie**: Kompilacja `dotnet build` (0 błędów, 0 ostrzeżeń), test odczytu 3 notatek utworzonych w tej samej minucie z `## Podtytuł w treści` i polskimi znakami (`LoadedCount=3`, kolejność od najnowszej zachowana, treść nienaruszona) oraz pomiar startu okna (`StartupMs=1344 ms` < 2000 ms).
- **Status**: ZALICZONE (`T06: odczyt notatek`).

### T07 — Walidacja pustego tytułu, brak pliku `notatki.md` i błędy I/O
- **Polecenie**: Dopracowanie obsługi braku pliku `notatki.md`, walidacji pustego/białego tytułu oraz szczegółowych polskich komunikatów dla `UnauthorizedAccessException`, `DirectoryNotFoundException` i `IOException` w `MainViewModel.cs` i `MarkdownNoteStorageService.cs`.
- **Sprawdzenie**: `dotnet build` (0 błędów, 0 ostrzeżeń) oraz test wszystkich przypadków brzegowych: brak pliku (`Count=0 HasError=False`), pusty tytuł i same spacje (`CanSave=False`), tytuł niepusty (`CanSave=True`), zapis przy atrybucie Tylko do odczytu (`HasError=True`, polski komunikat błędu, `FileIntact=True`).
- **Status**: ZALICZONE (`T07: walidacja tytułu`).

---

## Weryfikacja kryteriów akceptacji (K1–K7)

*(Sekcja zostanie uzupełniona rzeczywistymi wynikami w trakcie realizacji T05–T08).*
