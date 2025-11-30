# DbMetaTool

## Opis projektu

**DbMetaTool** to konsolowa aplikacja .NET służąca do zarządzania baza danych Firebird 5.0.  

---

## Funkcjonalności

1. **Build Database** – tworzenie nowej bazy danych na podstawie zestawu skryptów SQL:  
   - domeny  
   - tabele  
   - procedury  

2. **Export Scripts** – generowanie skryptów metadanych z istniejącej bazy Firebird, w tym:  
   - nazwy i definicje domen  
   - struktura tabel  
   - definicje procedur  

3. **Update Database** – aktualizacja istniejącej bazy na podstawie przygotowanych skryptów SQL.  
   - Obsługuje pomijanie obiektów już istniejących  
   - Raportuje błędy i wycofuje transakcje w przypadku krytycznych problemów  

---

## Podejście do tworzenia aplikacji

Projekt został napisany w języku C# z użyciem **.NET 8** i biblioteki **FirebirdSql.Data.FirebirdClient**.  
Kluczowe elementy podejścia:

- **Modularność:** oddzielne klasy odpowiadające za generowanie skryptów (`ScriptGenerator`), wykonanie ich w bazie (`ScriptExecutor`) oraz eksport metadanych (`ScriptsExporter`).  
- **Bezpieczeństwo wykonania skryptów:** obsługa transakcji, wycofywanie zmian w przypadku błędów.  
- **Reużywalność kodu:** wspólna metoda do dzielenia skryptów SQL (`SqlUtils.SplitSqlStatements`) obsługująca standardowy terminator `;` oraz niestandardowy `SET TERM`.  
- **Rozszerzalność:** łatwe dodawanie nowych typów obiektów bazy lub dodatkowych operacji dzięki spójnemu modelowi danych (`ObjectDomain`, `ObjectTable`, `ObjectProcedure`).  

---

## Ograniczenia i scenariusze nie w pełni działające

- **Eksport procedur z istniejącej bazy:**  
  W Firebird 5.0 kolumna `RDB$PROCEDURE_SOURCE` zwraca `NULL` dla niektórych procedur lub w zależności od konfiguracji bazy.  
  W związku z tym, funkcja eksportu procedur nie generuje pełnego kodu źródłowego procedur – w pliku `procedures.sql` zostają tylko nazwy procedur bez ich implementacji.  
  Pozostałe obiekty, takie jak domeny i tabele, są eksportowane poprawnie.  


