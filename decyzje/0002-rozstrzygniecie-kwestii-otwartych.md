# 0002. Rozstrzygnięcie kwestii otwartych specyfikacji 001

- **Status**: Zaakceptowana
- **Data**: 2026-12-10
- **Autor**: Maksymilian Górka

---

## Kontekst

W pliku `specs/001-notatnik/spec.md` (wersja po przeglądzie Pierwszego Czytelnika) w sekcji `## 6. Do ustalenia` pozostało pięć otwartych decyzji dotyczących zachowania aplikacji w wersji 001. Dodatkowo analiza przedimplementacyjna wykazała potrzebę doprecyzowania trzech kwestii brzegowych w odczycie i zapisie notatek:
1. Zachowania aplikacji, gdy plik `notatki.md` jeszcze nie istnieje.
2. Kolejności notatek zapisanych w obrębie tej samej minuty (ten sam znacznik `YYYY-MM-DD HH:mm`).
3. Odporności podziału notatek w pliku `notatki.md`, gdy treść wpisu zawiera nagłówek Markdown `## `.

---

## Decyzje

1. **Domyślna lokalizacja pliku danych (`notatki.md`) — Wariant A**:
   - Plik `notatki.md` jest przechowywany bezpośrednio w bieżącym katalogu roboczym uruchomienia aplikacji.
   - Zapewnia to maksymalną przenośność, łatwość wglądu i weryfikacji pliku na dysku oraz pełną zgodność z zasadą lokalności danych (Art. 2 Konstytucji).

2. **Sposób prezentacji treści w panelu podglądu — Wariant B**:
   - Panel podglądu prezentuje czysty tekst notatki dokładnie tak, jak został wpisany przez użytkownika, bez renderowania HTML/WYSIWYG.
   - Gwarantuje to pełną wierność znaków diakrytycznych i brak niepożądanych zależności zewnętrznych w wersji 001.

3. **Zachowanie przy zewnętrznej modyfikacji pliku — Wariant A**:
   - Odczyt pliku `notatki.md` odbywa się podczas uruchamiania programu, a każda nowa notatka jest dopisywana i odzwierciedlana na liście natychmiast po zapisie z poziomu aplikacji.
   - Rezygnacja z obserwatora plików w tle eliminuje konflikty blokad I/O oraz zachowuje prostotę i szybkość startu (< 2 s).

4. **Skróty klawiszowe i nawigacja formularza**:
   - Formularz zachowuje standardową nawigację klawiszem `Tab` między polami oraz obsługę wstawiania nowej linii klawiszem `Enter` w wielowierszowym polu treści.
   - Dodatkowe globalne skróty klawiszowe (np. `Ctrl+S`) nie wchodzą w zakres wersji 001.

5. **Limit długości tytułu notatki**:
   - Brak sztywnego limitu liczby znaków w polu tytułu; długie tytuły są czytelnie zawijane lub przycinane wizualnie wyłącznie na liście, bez obcinania zapisywanych danych w pliku `notatki.md`.
   - Nadmiarowe białe znaki na początku i końcu tytułu oraz ewentualne znaki końca linii wklejone do pola tytułu nie mogą psuć jednowierszowego formatu nagłówka.

6. **Brak pliku `notatki.md` przy uruchomieniu**:
   - Gdy plik `notatki.md` nie istnieje w katalogu roboczym, aplikacja uruchamia się poprawnie bez komunikatu o błędzie, wyświetla pustą listę notatek oraz komunikat zachęty w panelu podglądu.
   - Plik `notatki.md` zostaje utworzony przy pierwszym poprawnym zapisie notatki.

7. **Kolejność wpisów w tej samej minucie i ochrona nagłówków w treści**:
   - Nowa notatka jest umieszczana na początku pliku `notatki.md` oraz na początku listy (indeks 0), co gwarantuje kolejność od najnowszej nawet wtedy, gdy kilka notatek zostanie zapisanych w tej samej minucie.
   - Rozdzielanie wpisów podczas odczytu rozpoznaje wyłącznie nagłówki o pełnym wzorcu `## YYYY-MM-DD HH:mm — Tytuł`, dzięki czemu użycie `## ` w treści notatki nie rozbija jej na osobne wpisy.

---

## Skutki

- Specyfikacja `specs/001-notatnik/spec.md` nie zawiera już żadnych nierozstrzygniętych punktów i jest gotowa do przygotowania świeżego planu realizacji oraz listy zadań.
