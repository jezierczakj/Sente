# DbMetaTool

**DbMetaTool** to narzędzie CLI w C#, służące do zarządzania metadanymi bazy **Firebird 5.0** przy użyciu skryptów SQL.

Umożliwia:
- budowę nowej bazy danych,
- aktualizację istniejącej bazy,
- (planowane) eksport metadanych do skryptów.

---

## Wymagania

- .NET 6.0+
- Firebird 5.0
- NuGet: `FirebirdSql.Data.FirebirdClient`

---

## Polecenia

### build-db

**Opis:**  
Tworzy nową bazę danych Firebird i buduje jej strukturę na podstawie skryptów SQL.

**Działanie:**
- tworzy plik bazy danych (`database.fdb`)
- wykonuje skrypty w odpowiedniej kolejności:
  1. `CREATE DOMAIN`
  2. `CREATE TABLE`
  3. `CREATE PROCEDURE`

### update-db

**Opis:**  
Aktualizuje istniejącą bazę danych na podstawie skryptów SQL.

**Działanie:**
- wczytuje pliki `.sql` z katalogu,
- wykonuje:
  - `ALTER DOMAIN`
  - `ALTER TABLE`
  - `ALTER / CREATE OR ALTER PROCEDURE`
- kolejność: domeny → tabele → procedury,
- błędy są wypisywane w konsoli.

### export-scripts

**Opis:**  
Eksportuje metadane bazy danych do plików SQL.

**Status:**  
🚧 Niezaimplementowana, ze względu na duże trudności ze znalezieniem jakichkolwiek informacji na ten temat, zarówno w internecie jak i przy pomocy sztucznej inteligencji. Jedyne znalezione rozwiązanie uwzględniało użycie isql, jednak i to nie dało zamierzonych rezultatów. Testowana komenda extract nie działa w przypadku Firebird. Przy ograniczonej ilości danych najsensowniejszym działaniem wydaje się manualny eksport z użyciem IBExpert.
