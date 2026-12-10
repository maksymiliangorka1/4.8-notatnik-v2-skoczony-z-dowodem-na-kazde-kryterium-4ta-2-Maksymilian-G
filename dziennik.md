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

---

## Weryfikacja kryteriów akceptacji (K1–K7)

*(Sekcja zostanie uzupełniona rzeczywistymi wynikami w trakcie realizacji T05–T08).*
