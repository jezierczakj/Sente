# Copilot Instructions for Sente (DbMetaTool)

## Project Overview

**Sente** is a CLI database metadata management tool for Firebird 5.0 (FB5). It provides three core operations:
- **`build-db`** - Create new FB5 databases by executing SQL scripts
- **`export-scripts`** - Extract metadata and generate migration scripts from existing FB5 databases  
- **`update-db`** - Apply schema updates to running FB5 databases via script execution

The project is written in C# (.NET) and currently contains only `Program.cs` with method stubs that throw `NotImplementedException`.

## Architecture & Data Flow

### Command Pattern
[Program.cs](Program.cs#L27-L60) implements a simple command dispatcher:
```
args[0] → Command switch → Extract parameters via GetArgValue() → Execute operation → Return exit code
```

Key pattern: Parameters follow `--flag value` format. Missing parameters throw `ArgumentException`.

### Three Core Operations

**BuildDatabase()** - Orchestrates database creation:
1. Create empty FB5 database at specified directory
2. Parse `.sql`/`.json`/`.txt` scripts from scripts directory
3. Execute in sequence (domains → tables → stored procedures)
4. Report success/errors

**ExportScripts()** - Metadata extraction pipeline:
1. Connect via provided connection string
2. Query FB5 system tables for domains, tables (with columns), stored procedures
3. Generate output files in requested format

**UpdateDatabase()** - Safe schema migration:
1. Connect to existing database
2. Execute provided scripts respecting safe ordering
3. Ensure backward compatibility

## Development Patterns & Conventions

### Error Handling
- Wrap implementations in try-catch at Main level ([Program.cs](Program.cs#L24))
- Throw `ArgumentException` for missing parameters ([Program.cs](Program.cs#L74))
- Console output for user feedback (Polish language preferred)
- Return exit codes: `0` (success), `1` (invalid command), `-1` (exception)

### Code Structure
- Static class, static methods only (no instance state needed yet)
- XML documentation comments above public methods
- Parameter validation happens in Main before calling operations

### Firebird 5.0 Integration Points

When implementing FB5 operations:
- Connection strings: Use standard Firebird format (`Database=<path>;User=...;Password=...`)
- Metadata tables: Query `RDB$FIELDS` (domains), `RDB$RELATIONS` (tables), `RDB$PROCEDURES` (procedures)
- Script ordering: Always execute domains before tables before procedures
- Charset handling: Firebird uses UTF-8 by default in FB5

## Next Implementation Steps

1. **Add Firebird client dependency** - Install Firebird .NET provider (e.g., `FirebirdSql.Data.FirebirdClient`)
2. **Implement BuildDatabase()** - Start with FB5 database creation and basic script parsing
3. **Implement ExportScripts()** - Use ADO.NET to query metadata tables
4. **Implement UpdateDatabase()** - Wrap in transaction with rollback safety
5. **Add logging/progress reporting** - Replace simple Console.WriteLine with structured output

## Running & Testing

```bash
# Build database from scripts
dotnet run build-db --db-dir "C:\db\fb5" --scripts-dir "C:\scripts"

# Export metadata
dotnet run export-scripts --connection-string "Database=mydb;User=sysdba;Password=masterkey" --output-dir "C:\out"

# Update database
dotnet run update-db --connection-string "..." --scripts-dir "C:\scripts"
```

No test framework configured yet. Consider adding xUnit or NUnit for metadata parsing/validation tests.
