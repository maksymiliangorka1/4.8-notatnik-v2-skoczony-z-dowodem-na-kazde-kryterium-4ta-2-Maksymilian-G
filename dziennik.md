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

### T08 — Końcowa weryfikacja i dziennik dowodów
- **Polecenie**: Utworzenie projektu `Notatnik.Tests`, uruchomienie `dotnet build Notatnik/Notatnik.csproj`, `dotnet test Notatnik.Tests/Notatnik.Tests.csproj`, prób uruchomienia `Notatnik.exe` (bez pliku `notatki.md` oraz z 3 notatkami) i niezależnego przeglądu końcowego.
- **Sprawdzenie**: `dotnet build` (0 błędów, 0 ostrzeżeń), `dotnet test` (8/8 testów zaliczonych w 368 ms), uruchomienia `Notatnik.exe` (`EmptyStart` `1160 ms`/`1161 ms`, `WithNotesStart` `1130 ms`).
- **Status**: ZALICZONE (`T08: końcowa weryfikacja`).

---

## Weryfikacja kryteriów akceptacji (K1–K7)

### K1 — Obsługa polskich znaków
- **Opis sprawdzenia**: Zapisano i odczytano notatki zawierające wszystkie polskie znaki diakrytyczne (`Zażółć gęślą jaźń ZAŻÓŁĆ GĘŚLĄ JAŹŃ`, `Pchnąć w tę łódź jeża lub ośm skrzyń fig`, oraz `Żółć, łąka i źdźbło` / `ą ć ę ł ń ó ś ź ż`) przy użyciu jawnego kodowania UTF-8 w `MarkdownNoteStorageService.cs` oraz uruchomiono aplikację z takim plikiem `notatki.md`.
- **Dowód (polecenie / plik)**: `dotnet test Notatnik.Tests/Notatnik.Tests.csproj` (`K1_PolishCharacters_ArePreservedInFileAndReload`) oraz `Notatnik/Services/MarkdownNoteStorageService.cs` (`new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)`).
- **Wynik rzeczywisty**: Test `K1_PolishCharacters_ArePreservedInFileAndReload` przeszedł; zawartość pliku `notatki.md` oraz kolekcja `reloaded.Notes` zachowały wiernie wszystkie polskie znaki bez zniekształceń.
- **Status**: `PRZECHODZI`.

### K2 — Aktualność listy notatek
- **Opis sprawdzenia**: Zapisano kolejno trzy notatki (w tym `Notatka z godziny 12:00`), sprawdzając kolejność na liście, wyczyszczenie formularza po zapisie, zablokowanie `CanSave` oraz wywołanie powrotu fokusu do pola tytułu (`RequestTitleFocus` powiązane z `TitleTextBox.Focus()` w `MainWindow.axaml.cs`).
- **Dowód (polecenie / plik)**: `dotnet test Notatnik.Tests/Notatnik.Tests.csproj` (`K2_ListUpdatesImmediatelyNewestFirstAndFormResetsWithTitleFocus`) oraz `Notatnik/ViewModels/MainViewModel.cs` (`Notes.Insert(0, note)` i `RequestTitleFocus`).
- **Wynik rzeczywisty**: `vm.Notes.Count == 3`, `vm.Notes[0].Title == "Notatka z godziny 12:00"`, `NewNoteTitle == ""`, `NewNoteContent == ""`, `CanSave == false`, `focusRequests == 3`.
- **Status**: `PRZECHODZI`.

### K3 — Bezpieczeństwo zapisu
- **Opis sprawdzenia**: Zapisano 3 notatki, dopisano 4. notatkę sprawdzając liczbę nagłówków `## YYYY-MM-DD HH:mm — ` w `notatki.md`, a następnie ustawiono atrybut `FileAttributes.ReadOnly` na pliku i podjęto próbę zapisu kolejnej notatki.
- **Dowód (polecenie / plik)**: `dotnet test Notatnik.Tests/Notatnik.Tests.csproj` (`K3_SavePreservesPreviousNotesAndHandlesReadOnlySafely`) oraz `Notatnik/Services/MarkdownNoteStorageService.cs` (zapis atomowy przez `.notatki.<guid>.tmp` z `FileOptions.WriteThrough` i `File.Replace`/`File.Move`).
- **Wynik rzeczywisty**: Plik po 4. notatce zawierał dokładnie 4 nagłówki; przy atrybucie `ReadOnly` zapis ustawił `HasError == true` i polski komunikat `Brak uprawnień do zapisu pliku notatek (plik może być tylko do odczytu).`, aplikacja nie przerwała pracy, a treść pliku pozostała w 100% nienaruszona (`beforeReadOnly == afterReadOnly`).
- **Status**: `PRZECHODZI`.

### K4 — Blokada zapisu pustej notatki
- **Opis sprawdzenia**: Sprawdzono stan `CanSave` oraz `SaveNoteCommand.CanExecute(null)` i wywołano `SaveNoteAsync()` dla pustego tytułu (`""` przy niepustej treści `Przykładowy tekst`), tytułu z samych białych znaków (`"   \t  "`) oraz tytułu niepustego (`"A"`).
- **Dowód (polecenie / plik)**: `dotnet test Notatnik.Tests/Notatnik.Tests.csproj` (`K4_EmptyOrWhitespaceTitleBlocksSavingAndDoesNotTouchDisk`) oraz `Notatnik/MainWindow.axaml` (`IsEnabled="{Binding CanSave}"` na `SaveButton`).
- **Wynik rzeczywisty**: Dla `""` i `"   \t  "` zarówno `CanSave`, jak i `CanExecute` zwróciły `false`, plik `notatki.md` nie został utworzony, a lista pozostała pusta; dla `"A"` `CanSave` i `CanExecute` zwróciły `true`. Dodatkowy test `Spec65_PastedNewlinesInTitleAreNormalizedToSingleLineHeader` potwierdził też sprowadzenie wklejonych końców linii do jednego wiersza.
- **Status**: `PRZECHODZI`.

### K5 — Działanie po ponownym uruchomieniu
- **Opis sprawdzenia**: Zapisano notatki (w tym notatkę zawierającą wewnątrz treści nagłówek `## Podtytuł wewnątrz treści`), odtworzono stan w nowej instancji `MainViewModel` poprzez `LoadNotesAsync()`, a także zmierzono rzeczywisty czas startu `Notatnik.exe` z 3 zapisanymi notatkami w `notatki.md`.
- **Dowód (polecenie / plik)**: `dotnet test Notatnik.Tests/Notatnik.Tests.csproj` (`K5_NotesAndMarkdownHeadingsInBodyPersistAcrossRestart`) oraz uruchomienie `Notatnik\bin\Debug\net10.0\Notatnik.exe` w katalogu roboczym z `notatki.md`.
- **Wynik rzeczywisty**: Nowa sesja wczytała 2 notatki od najnowszej z nienaruszoną treścią (w tym `## Podtytuł wewnątrz treści`); aplikacja GUI `Notatnik.exe` uruchomiła okno `Notatnik-V2` w `1130 ms` (< `2000 ms`).
- **Status**: `PRZECHODZI`.

### K6 — Podgląd wybranej notatki i ochrona szkicu
- **Opis sprawdzenia**: Sprawdzono komunikat stanu pustego przed wyborem notatki, wpisano roboczy tekst `Mój szkic` i treść roboczą do formularza, a następnie zmieniono `SelectedNote` na pozycję z listy.
- **Dowód (polecenie / plik)**: `dotnet test Notatnik.Tests/Notatnik.Tests.csproj` (`K6_PreviewDisplaysSelectedNoteAndProtectsDraftInput`) oraz `Notatnik/MainWindow.axaml` (oddzielny panel formularza i panel podglądu).
- **Wynik rzeczywisty**: Przed wyborem `HasNoSelectedNote == true` oraz `PreviewPlaceholder == "Wybierz notatkę z listy, aby wyświetlić jej treść"`; po wyborze notatki `PreviewTitle == "Pierwsza"`, `PreviewContent == "Treść pierwszej"`, a `NewNoteTitle == "Mój szkic"` i `NewNoteContent == "Robocza treść szkicu"` pozostały nienaruszone.
- **Status**: `PRZECHODZI`.

### K7 — Zachowanie przy braku pliku danych
- **Opis sprawdzenia**: Uruchomiono wczytywanie w katalogu bez `notatki.md` zarówno w teście automatycznym, jak i przez realny start `Notatnik.exe` w pustym katalogu roboczym, a następnie sprawdzono utworzenie `notatki.md` przy pierwszym zapisie.
- **Dowód (polecenie / plik)**: `dotnet test Notatnik.Tests/Notatnik.Tests.csproj` (`K7_MissingFileStartsCleanlyWithoutErrorAndCreatesFileOnFirstSave`) oraz uruchomienie `Notatnik\bin\Debug\net10.0\Notatnik.exe` w świeżym katalogu tymczasowym bez pliku `notatki.md`.
- **Wynik rzeczywisty**: W teście `Notes` było puste, `HasError == false`, a po pierwszym zapisie plik `notatki.md` powstał z 1 notatką; uruchomienie `Notatnik.exe` bez pliku otworzyło okno `Notatnik-V2` bez błędu (`FileCreatedOnEmptyStart=False`, czas startu `1160 ms` i `1161 ms` w dwóch próbach po rozgrzaniu; pierwsze uruchomienie bezpośrednio po kompilacji testów trwało `5018 ms` z powodu narzutu pierwszego skanu procesu).
- **Status**: `PRZECHODZI`.

---

## Końcowe wyniki budowania i testów (ETAP 8)

- **`dotnet build Notatnik/Notatnik.csproj`**: Kompilacja powiodła się, **0 ostrzeżeń**, **0 błędów**.
- **`dotnet test Notatnik.Tests/Notatnik.Tests.csproj`**: **8/8 testów zaliczonych** (`niepowodzenie: 0, powodzenie: 8, pominięto: 0, łącznie: 8, czas trwania: 368 ms`).

---

## Opis problemu specyfikacji (obowiązkowy akapit)

1. **W którym miejscu specyfikacja okazała się niepełna lub błędna?**
   W pierwotnej specyfikacji odziedziczonej z zadania 4.3 (`specs/001-notatnik/spec.md`) sekcja `## 6. Do ustalenia` pozostawiała pięć nierozstrzygniętych decyzji (lokalizacja `notatki.md`, sposób prezentacji treści w podglądzie, reakcja na zewnętrzne modyfikacje, skróty klawiszowe, limit długości tytułu). Dodatkowo w specyfikacji brakowało jawnego kryterium zachowania programu przy braku pliku `notatki.md` podczas pierwszego uruchomienia lub po usunięciu pliku, doprecyzowania kolejności wpisów zapisanych w obrębie tej samej minuty (`YYYY-MM-DD HH:mm`) oraz jednoznacznego rozstrzygnięcia odporności na znaczniki `## ` w treści i znaki nowej linii w tytule.
2. **Jak odkryto problem?**
   Luki wykryto podczas systematycznego przeglądu specyfikacji na ETAPIE 2, weryfikując przypadki brzegowe zapisu, odczytu, sortowania, pustego tytułu, braku pliku oraz ponownego uruchomienia programu.
3. **Którego kryterium dotyczył?**
   Brak pliku dotyczył bezpośrednio nowego **K7** (dopisano brakujące wymaganie i kryterium akceptacji), kolejność w tej samej minucie i ochrona `## ` w treści dotyczyły **K2** i **K5**, natomiast jednoznaczność podglądu czystego tekstu i jednowierszowego nagłówka wiązała się z **K1** i **K6**.
4. **Czy najpierw poprawiono specyfikację, czy kod?**
   Najpierw poprawiono specyfikację (`specs/001-notatnik/spec.md`) oraz utworzono decyzję `decyzje/0002-rozstrzygniecie-kwestii-otwartych.md` i zacommitowano je (`8195551`) **przed** utworzeniem planu (`c5d24e0`), listy zadań (`cf5eebe`) i napisaniem jakiegokolwiek kodu (`0a6d472`–`d69f282`).
5. **Co następnym razem zostanie zapisane inaczej?**
   Już w pierwszej wersji specyfikacji warto umieścić osobny przypadek brzegowy dla braku pliku danych (pierwszego uruchomienia), jawnie określić regułę rozstrzygania kolejności przy identycznym znaczniku czasu co do minuty oraz nie pozostawiać otwartych wariantów w sekcji „Do ustalenia” przed przejściem do fazy planu.

---

## Wynik niezależnego przeglądu końcowego („Druga para oczu”)

- Przeprowadzono niezależny przegląd w świeżym kontekście (subagent `research`, z przekazaniem `konstytucja.md`, `specs/001-notatnik/spec.md`, `git log --oneline` i `git diff 8195551..HEAD`).
- Recenzent potwierdził:
  1. Brak błędów poprawności i brak niezgodności z wymaganiami w kodzie `Notatnik/`.
  2. Pełną zgodność z `konstytucja.md` (brak sieci, lokalny plik `notatki.md` w UTF-8, język polski, Avalonia UI).
  3. Brak funkcji spoza zakresu (brak wyszukiwania, edycji/usuwania z UI, baz binarnych, HTML/WYSIWYG i skrótów spoza zakresu).
  4. Zgodność historii commitów z zadaniami (`spec`, `plan`, `tasks`, `T01`–`T07`), wskazując jako jedyne luki niedomknięte jeszcze wówczas zadanie `T08` (niezacommitowany katalog `Notatnik.Tests/`, pusta sekcja dowodów w `dziennik.md`, odhaczenie `T08` w `tasks.md`, zmiana BOM w `Notatnik.csproj`) oraz brak testu jednostkowego dla `SanitizeTitle` (wklejone znaki końca linii w tytule).
- Wszystkie wskazane przez recenzenta luki zostały usunięte w ramach finalizacji `T08`: przywrócono `Notatnik.csproj`, dodano test `Spec65_PastedNewlinesInTitleAreNormalizedToSingleLineHeader`, powtórzono `dotnet build` i `dotnet test` (8/8) oraz uzupełniono niniejszy `dziennik.md`.

---

## Uwagi wymagające rzetelnego odnotowania (Warunek 4 i zmiana ręczna T04)

- **Zadanie T04 (układ okna)**: Na wyraźne polecenie użytkownika (*„wprowadz za mnie wszystko i push”*) układ okna w `Notatnik/MainWindow.axaml` i `Notatnik/MainWindow.axaml.cs` został przygotowany przez agenta — zgodnie z zasadą uczciwości nie jest tutaj deklarowany jako zmiana wykonana ręcznie.
- **Przegląd cudzej specyfikacji i cudzego pliku `notatki.md` (ETAP 11, Warunek 4)**: Materiały innej osoby (cudza specyfikacja i plik `notatki.md`) nie zostały dostarczone w repozytorium ani przez użytkownika, dlatego taki przegląd **nie został wykonany ani sfabrykowany** i wymaga ewentualnego dostarczenia plików przez użytkownika.
