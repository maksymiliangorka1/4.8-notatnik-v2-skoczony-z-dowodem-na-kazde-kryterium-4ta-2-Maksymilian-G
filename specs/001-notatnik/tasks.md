# Zadania implementacyjne: Notatnik (wersja 001)

Lista atomowych zadań prowadzących do pełnej realizacji specyfikacji `specs/001-notatnik/spec.md` zgodnie z `specs/001-notatnik/plan.md`. Obowiązuje zasada: **jedno zadanie = jeden commit**, a odhaczenie zadania następuje wyłącznie po pozytywnym przejściu sprawdzenia warunku „Gotowe, gdy”.

---

- [x] **T01 — Szablon projektu**
  - **Zakres pracy**: Utworzenie bazowej aplikacji Avalonia UI poleceniem `dotnet new avalonia.app -o Notatnik` oraz utworzenie pliku `.gitignore` wykluczającego katalogi `bin/`, `obj/` oraz pliki tymczasowe (`.tmp`, ustawienia IDE).
  - **Zamykane kryteria specyfikacji**: Podstawa technologiczna zgodna z Art. 6 Konstytucji (`Notatnik/Notatnik.csproj`, Avalonia UI, .NET, C#, `.axaml`).
  - **Gotowe, gdy**: `dotnet build` w katalogu `Notatnik` kończy się bez błędów, `git status` nie śledzi `bin/` ani `obj/`, a `dotnet run --project Notatnik` uruchamia puste okno aplikacji.
  - **Proponowany commit**: `T01: szablon`

- [x] **T02 — Model notatki i struktura ViewModelu**
  - **Zakres pracy**: Utworzenie modelu `Notatnik/Models/Note.cs` (`Title`, `Content`, `CreatedAt` oraz formatowanie nagłówka `## YYYY-MM-DD HH:mm — Tytuł`), klasy bazowej `Notatnik/ViewModels/ViewModelBase.cs` (`INotifyPropertyChanged`), szkieletu `Notatnik/ViewModels/MainViewModel.cs` z polskimi tekstami interfejsu oraz podpięcie `MainViewModel` jako `DataContext` okna w `Notatnik/App.axaml.cs`.
  - **Zamykane kryteria specyfikacji**: Podstawa danych oraz etykiet pod K1, K2, K5, K6 (oraz Art. 5 Konstytucji).
  - **Gotowe, gdy**: `dotnet build` kompiluje projekt z zerem błędów i zerem ostrzeżeń, a okno aplikacji uruchamia się z podpiętym `MainViewModel`.
  - **Proponowany commit**: `T02: struktura interfejsu`

- [x] **T03 — Pola notatki, podgląd i ochrona szkicu w ViewModelu**
  - **Zakres pracy**: Rozbudowa `Notatnik/ViewModels/MainViewModel.cs` o pełną obsługę właściwości `NewNoteTitle`, `NewNoteContent`, kolekcji `Notes`, wybranej notatki `SelectedNote`, czystego tekstu podglądu ze stanem pustym (*„Wybierz notatkę z listy, aby wyświetlić jej treść”*), sygnału powrotu fokusu do pola tytułu po zapisie oraz pełną izolację szkicu w formularzu podczas zmiany zaznaczenia na liście.
  - **Zamykane kryteria specyfikacji**: Część logiczna K1 (polskie znaki w modelu/VM), K2 (cykl formularza i powrót fokusu) oraz K6 (podgląd wybranej notatki bez naruszania szkicu).
  - **Gotowe, gdy**: Projekt kompiluje się bez ostrzeżeń, zmiana `SelectedNote` aktualizuje wyłącznie stan podglądu (nie zmienia `NewNoteTitle` ani `NewNoteContent`), a brak selekcji prezentuje wymagany komunikat zachęty.
  - **Proponowany commit**: `T03: pola notatki`

- [x] **T04 — Układ okna głównego (wykonane przez agenta na wyraźne polecenie użytkownika)**
  - **Zakres pracy**: Zaprojektowanie i wpisanie przez użytkownika układu w `Notatnik/MainWindow.axaml` (oraz podpięcie fokusu pola tytułu w `Notatnik/MainWindow.axaml.cs`): lewy panel listy notatek (`Lista notatek`, `ListBox` pokazujący tytuł i datę `YYYY-MM-DD HH:mm`), prawy panel górny z formularzem (`Tytuł`, jednowierszowy `TextBox`, `Treść`, wielowierszowy `TextBox` z zawijaniem i `AcceptsReturn="True"`, przycisk `Zapisz notatkę`), prawy panel dolny z podglądem czystego tekstu oraz komunikatem stanu pustego, a także pasek błędów wyświetlający komunikaty po polsku.
  - **Zamykane kryteria specyfikacji**: Warstwa prezentacji dla K1, K2, K4, K6 i Art. 5 Konstytucji.
  - **Gotowe, gdy**: `dotnet build` i `dotnet run --project Notatnik` otwierają okno z widocznymi wszystkimi trzema panelami, polskimi etykietami oraz działającymi wiązaniami do `MainViewModel`.
  - **Proponowany commit**: `T04: układ okna`

- [x] **T05 — Bezpieczny zapis notatek do pliku `notatki.md`**
  - **Zakres pracy**: Utworzenie `Notatnik/Services/INoteStorageService.cs` oraz `Notatnik/Services/MarkdownNoteStorageService.cs` z bezpiecznym zapisem atomowym w UTF-8 do pliku `notatki.md` w bieżącym katalogu roboczym (zapis przez plik tymczasowy `.tmp` i bezpieczna podmiana, umieszczanie nowej notatki na początku pliku `## YYYY-MM-DD HH:mm — Tytuł`, ochrona istniejących wpisów), oraz podpięcie zapisu do `SaveNoteCommand` w `MainViewModel` (natychmiastowe wstawienie na indeks 0 listy i wyczyszczenie formularza).
  - **Zamykane kryteria specyfikacji**: K1 (zapis polskich znaków w UTF-8), K2 (natychmiastowa aktualizacja na górze listy i czyszczenie formularza), K3 (ochrona przed uszkodzeniem dotychczasowych notatek).
  - **Gotowe, gdy**: Zapisanie notatki przez aplikację tworzy/aktualizuje `notatki.md` w UTF-8 z nowym wpisem na samej górze w wymaganym formacie, poprzednie notatki pozostają nienaruszone, a formularz się czyści.
  - **Proponowany commit**: `T05: zapis notatek`

- [ ] **T06 — Odczyt notatek z pliku `notatki.md` i start po ponownym uruchomieniu**
  - **Zakres pracy**: Implementacja metody odczytu w `MarkdownNoteStorageService` parsującej `notatki.md` w UTF-8 według dokładnego wzorca nagłówka `## YYYY-MM-DD HH:mm — Tytuł` (odporność na `## ` użyte wewnątrz treści notatki, zachowanie kolejności od najnowszej także w obrębie tej samej minuty) oraz automatyczne ładowanie listy przy starcie `MainViewModel` / okna głównego.
  - **Zamykane kryteria specyfikacji**: K1 (odczyt polskich znaków UTF-8), K5 (odczyt wszystkich notatek po ponownym uruchomieniu w kolejności od najnowszej, czas startu < 2 s), K6 (wierny podgląd wczytanych notatek).
  - **Gotowe, gdy**: Po dodaniu kilku notatek (w tym z `## ` w treści i polskimi znakami), zamknięciu i ponownym uruchomieniu aplikacji okno otwiera się w < 2 s, a wszystkie notatki wyświetlają się od najnowszej z nienaruszoną treścią.
  - **Proponowany commit**: `T06: odczyt notatek`

- [ ] **T07 — Walidacja pustego tytułu, brak pliku `notatki.md` i błędy I/O**
  - **Zakres pracy**: Dopracowanie walidacji tytułu w `MainViewModel` (`CanSave` aktywne tylko dla `!string.IsNullOrWhiteSpace(NewNoteTitle)`, przycinanie końców linii w tytule przed zapisem nagłówka), czysta obsługa braku pliku `notatki.md` przy uruchomieniu (pusta lista, brak komunikatu błędu, utworzenie pliku przy pierwszym zapisie) oraz obsługa wyjątków I/O (`UnauthorizedAccessException`, `IOException`) wyświetlająca polski komunikat w pasku błędów bez przerywania działania programu.
  - **Zamykane kryteria specyfikacji**: K3 (obsługa błędu zapisu np. plik Tylko do odczytu bez utraty danych i bez awarii), K4 (blokada zapisu przy pustym tytule lub samych białych znakach), K7 (czyste uruchomienie przy braku pliku `notatki.md`).
  - **Gotowe, gdy**: Przy pustym tytule lub samych spacjach przycisk zapisu jest nieaktywny; usunięcie `notatki.md` nie powoduje błędu przy starcie; ustawienie atrybutu Tylko do odczytu na `notatki.md` powoduje wyświetlenie polskiego komunikatu błędu przy próbie zapisu bez zamknięcia aplikacji i bez uszkodzenia pliku.
  - **Proponowany commit**: `T07: walidacja tytułu`

- [ ] **T08 — Końcowa weryfikacja i dziennik dowodów**
  - **Zakres pracy**: Utworzenie projektu testowego `Notatnik.Tests` weryfikującego automatycznie K1–K7, wykonanie pełnych testów końcowych aplikacji (`dotnet build`, `dotnet test`, `dotnet run` dla wszystkich scenariuszy z ETAPU 8) oraz uzupełnienie pełnego `dziennik.md` z dowodami dla każdego kryterium K1–K7, opisem problemu specyfikacji i wynikami niezależnego przeglądu.
  - **Zamykane kryteria specyfikacji**: Pełne domknięcie i udokumentowanie dowodów dla K1, K2, K3, K4, K5, K6, K7.
  - **Gotowe, gdy**: `dotnet build` i `dotnet test` przechodzą w 100% bez błędów, wszystkie próby uruchomionej aplikacji zakończyły się wynikiem pozytywnym, a `dziennik.md` zawiera kompletne wpisy dowodowe dla każdego kryterium.
  - **Proponowany commit**: `T08: końcowa weryfikacja`
