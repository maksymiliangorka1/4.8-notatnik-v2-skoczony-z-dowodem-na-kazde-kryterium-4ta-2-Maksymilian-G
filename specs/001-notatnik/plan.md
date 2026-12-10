# Plan realizacji: Notatnik (wersja 001)

## 1. Cel realizacji

Celem realizacji jest stworzenie desktopowej aplikacji **Notatnik-V2** w technologii C#, .NET i Avalonia UI, w pełni zgodnej z `konstytucja.md` oraz zatwierdzoną specyfikacją `specs/001-notatnik/spec.md` (wraz z decyzjami `decyzje/0001-format-pliku-notatek.md` i `decyzje/0002-rozstrzygniecie-kwestii-otwartych.md`).

Program ma umożliwiać pojedynczemu użytkownikowi na lokalnym komputerze szybkie tworzenie, bezpieczne zapisywanie do pliku `notatki.md` (Markdown UTF-8), przeglądanie od najnowszej oraz podglądanie notatek z zachowaniem pełnej obsługi polskich znaków, ochrony szkicu formularza, walidacji pustego tytułu, bezpiecznej obsługi braku pliku i błędów zapisu oraz startem poniżej 2 sekund.

---

## 2. Lista wszystkich plików, które zostaną utworzone

### Pliki konfiguracji i dokumentacji weryfikacyjnej
- `.gitignore` — wykluczenie katalogów kompilacji (`bin/`, `obj/`), artefaktów IDE oraz plików tymczasowych (`.tmp`).
- `dziennik.md` — dziennik weryfikacji każdego kryterium akceptacji (K1–K7), opisu problemu specyfikacji oraz niezależnego przeglądu.

### Pliki aplikacji (`Notatnik/`)
- `Notatnik/Notatnik.csproj` — plik projektu .NET / Avalonia UI (utworzony przez `dotnet new avalonia.app -o Notatnik`).
- `Notatnik/Program.cs` — punkt wejścia aplikacji i konfiguracja uruchomienia Avalonia.
- `Notatnik/App.axaml` — definicja zasobów i stylu aplikacji.
- `Notatnik/App.axaml.cs` — inicjalizacja okna głównego oraz wstrzyknięcie `MainViewModel` z serwisem zapisu.
- `Notatnik/app.manifest` — manifest aplikacji Windows wygenerowany przez szablon Avalonia.
- `Notatnik/Models/Note.cs` — model notatki (`Title`, `Content`, `CreatedAt`) oraz formatowanie nagłówka `## YYYY-MM-DD HH:mm — Tytuł`.
- `Notatnik/Services/INoteStorageService.cs` — interfejs odczytu i zapisu notatek.
- `Notatnik/Services/MarkdownNoteStorageService.cs` — implementacja odczytu i bezpiecznego zapisu atomowego pliku `notatki.md` w kodowaniu UTF-8.
- `Notatnik/ViewModels/ViewModelBase.cs` — bazowa klasa implementująca `INotifyPropertyChanged`.
- `Notatnik/ViewModels/MainViewModel.cs` — logika listy notatek (od najnowszej), formularza nowej notatki, walidacji tytułu, podglądu ze stanem pustym i obsługi błędów I/O po polsku.
- `Notatnik/MainWindow.axaml` — układ okna głównego (lewy panel listy, górny prawy formularz, dolny prawy podgląd, pasek błędu).
- `Notatnik/MainWindow.axaml.cs` — obsługa okna głównego oraz przenoszenia fokusu do pola tytułu po udanym zapisie.

### Pliki testów weryfikacyjnych (`Notatnik.Tests/`)
- `Notatnik.Tests/Notatnik.Tests.csproj` — projekt testowy xUnit do automatycznej weryfikacji logiki odczytu, zapisu, sortowania i walidacji.
- `Notatnik.Tests/NoteStorageAndViewModelTests.cs` — testy sprawdzające scenariusze kryteriów K1–K7.

---

## 3. Kolejność wykonywania prac

Prace zostaną zrealizowane w ściśle określonej kolejności etapów (jedno zadanie = jeden commit):

1. **Szablon aplikacji (T01)** — utworzenie projektu Avalonia UI (`dotnet new avalonia.app -o Notatnik`) i `.gitignore`, weryfikacja pustego okna przez `dotnet run`.
2. **Model danych i szkielet ViewModelu (T02)** — definicja `Note` oraz bazowego `MainViewModel` i podpięcie kontekstu danych w `App.axaml.cs`.
3. **Logika wprowadzania tytułu, treści i ochrony szkicu (T03)** — uzupełnienie właściwości formularza, wyczyszczenia po zapisie, powrotu fokusu oraz podglądu ze stanem pustym.
4. **Układ okna głównego (T04 — zmiana ręczna użytkownika)** — zbudowanie kompletnego widoku `MainWindow.axaml` z polskimi etykietami i wiązaniami do `MainViewModel`.
5. **Bezpieczny zapis notatek (T05)** — wdrożenie `INoteStorageService` i `MarkdownNoteStorageService` z zapisem atomowym UTF-8 do `notatki.md` (nowa notatka na początku pliku i na początku listy).
6. **Odczyt i wyświetlanie notatek po restarcie (T06)** — implementacja odpornego parsera `notatki.md` (rozpoznawanie wyłącznie nagłówków `## YYYY-MM-DD HH:mm — Tytuł`, ochrona `## ` w treści, kolejność od najnowszej nawet w tej samej minucie) i ładowanie przy starcie.
7. **Walidacja pustego tytułu, brak pliku i błędy I/O (T07)** — blokada zapisu przy pustym/białym tytule, czysty start przy braku pliku `notatki.md` oraz przechwytywanie błędów dyskowych z komunikatem po polsku.
8. **Końcowa weryfikacja i testy (T08)** — dodanie testów automatycznych `Notatnik.Tests`, wykonanie pełnych prób manualnych na uruchomionej aplikacji oraz uzupełnienie `dziennik.md`.

---

## 4. Zadania programistyczne i zamykane kryteria akceptacji

| Zadanie | Zakres programistyczny | Zamykane kryteria ze `spec.md` | Sposób sprawdzenia rezultatu |
| :--- | :--- | :--- | :--- |
| **T01** | Szablon `Notatnik` (`dotnet new avalonia.app -o Notatnik`) + `.gitignore` (`bin/`, `obj/`). | Podstawa techniczna (Konstytucja Art. 6) | `dotnet build` bez błędów i uruchomienie pustego okna przez `dotnet run --project Notatnik`. |
| **T02** | Model `Note.cs`, `ViewModelBase.cs`, szkielet `MainViewModel.cs`, podłączenie `DataContext` w `App.axaml.cs`. | Podstawa struktury pod K1, K2, K5, K6 | `dotnet build` bez błędów i ostrzeżeń; poprawne formatowanie nagłówka `## YYYY-MM-DD HH:mm — Tytuł`. |
| **T03** | Pola tytułu i treści, obsługa zaznaczenia notatki niezależnie od szkicu, stan pusty podglądu, sygnał powrotu fokusu. | Część K1, K2, K6 (formularz i ochrona szkicu) | Kompilacja oraz weryfikacja, że zmiana `SelectedNote` nie modyfikuje `NewNoteTitle` ani `NewNoteContent`. |
| **T04** | Ręczne utworzenie układu okna w `MainWindow.axaml` (lewa lista, prawy formularz, prawy podgląd, pasek błędów, polskie teksty). | Warstwa UI dla K1, K2, K4, K6 i Art. 5 | Kompilacja XAML, uruchomienie okna przez `dotnet run` i inspekcja obecności wszystkich kontrolek i polskich etykiet. |
| **T05** | `INoteStorageService` i zapis atomowy UTF-8 w `MarkdownNoteStorageService` (plik `.tmp` + podmiana, nowy wpis na początku), zapis w `MainViewModel`. | K1 (zapis UTF-8), K2 (lista na górze i czyszczenie pól), K3 (bezpieczeństwo zapisu) | Zapis notatki z poziomu aplikacji, sprawdzenie treści i kodowania UTF-8 pliku `notatki.md` oraz pozycji na liście. |
| **T06** | Odczyt `notatki.md` przy starcie, odporny parser nagłówków (ochrona `## ` w treści), kolejność od najnowszej także w tej samej minucie. | K1 (odczyt UTF-8), K5 (ponowne uruchomienie < 2 s), K6 (podgląd treści) | Zamknięcie i ponowne uruchomienie aplikacji, pomiar czasu startu, weryfikacja kolejności i treści wielolinijkowych z `## `. |
| **T07** | Walidacja `CanSave` (blokada pustego tytułu i samych spacji), czysty start bez pliku `notatki.md`, polskie komunikaty błędów I/O (ReadOnly). | K3 (błąd zapisu bez awarii), K4 (blokada pustej notatki), K7 (brak pliku) | Próba zapisu przy pustym tytule i samych spacjach, uruchomienie bez `notatki.md`, test zapisu przy atrybucie ReadOnly. |
| **T08** | Projekt testowy `Notatnik.Tests` + kompleksowa weryfikacja manualna K1–K7 i uzupełnienie `dziennik.md`. | Pełne domknięcie K1–K7 | `dotnet test`, `dotnet build`, `dotnet run`, weryfikacja wszystkich scenariuszy z ETAPU 8 oraz zapis dowodów w `dziennik.md`. |

---

## 5. Elementy pozostające poza zakresem

Zgodnie z punktem 4 `spec.md` oraz ADR 0002 w wersji 001 celowo nie realizuje się:
- połączeń sieciowych, synchronizacji, chmury, telemetrii ani kont użytkowników,
- wyszukiwania i filtrowania notatek,
- edycji oraz usuwania zapisanych notatek z poziomu interfejsu aplikacji,
- załączników, obrazów ani baz danych binarnych (SQLite itp.),
- renderowania Markdown jako HTML/WYSIWYG w panelu podglądu,
- automatycznego przeładowywania pliku po zmianach z zewnętrznego edytora w tle,
- dodatkowych globalnych skrótów klawiszowych (np. `Ctrl+S`) ani limitu długości tytułu.

---

## 6. Kontrola zgodności z konstytucją projektu

| Zasada z `konstytucja.md` | Sposób spełnienia w planie | Zgodność |
| :--- | :--- | :---: |
| **1. Architektura jednoosobowa i lokalna** | Brak kont, logowania, ról i wielodostępu; pojedyncza aplikacja desktopowa. | Zgodny |
| **2. Pełna suwerenność i lokalność danych** | Wszystkie notatki przechowywane wyłącznie w lokalnym pliku `notatki.md` w katalogu roboczym. | Zgodny |
| **3. Całkowity brak łączności sieciowej** | Brak wywołań sieciowych, HTTP, telemetrii i usług zewnętrznych. | Zgodny |
| **4. Otwarty i czytelny format zapisu** | Czysty plik Markdown `notatki.md` edytowalny w dowolnym edytorze tekstu. | Zgodny |
| **5. Język polski i obsługa polskich znaków** | Cały interfejs i komunikaty błędów po polsku; jawne użycie `Encoding.UTF8` bez BOM/zniekształceń. | Zgodny |
| **6. Oficjalny stos technologiczny** | .NET, C#, Avalonia UI i deklaratywne widoki `.axaml`. | Zgodny |
| **7. Nadrzędność konstytucji** | Plan nie wprowadza żadnych odstępstw ani funkcji sprzecznych z konstytucją lub `spec.md`. | Zgodny |
