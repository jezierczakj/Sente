using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FirebirdSql.Data.FirebirdClient;
using FirebirdSql.Data.Isql;


namespace DbMetaTool
{
    public static class Program
    {
        // Przykładowe wywołania:
        // DbMetaTool build-db --db-dir "C:\db\fb5" --scripts-dir "C:\scripts"
        // DbMetaTool export-scripts --connection-string "..." --output-dir "C:\out"
        // DbMetaTool update-db --connection-string "..." --scripts-dir "C:\scripts"
        public static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Użycie:");
                Console.WriteLine("  build-db --db-dir <ścieżka> --scripts-dir <ścieżka>");
                Console.WriteLine("  export-scripts --connection-string <connStr> --output-dir <ścieżka>");
                Console.WriteLine("  update-db --connection-string <connStr> --scripts-dir <ścieżka>");
                return 1;
            }

            try
            {
                var command = args[0].ToLowerInvariant();

                switch (command)
                {
                    case "build-db":
                        {
                            string dbDir = GetArgValue(args, "--db-dir");
                            string scriptsDir = GetArgValue(args, "--scripts-dir");

                            BuildDatabase(dbDir, scriptsDir);
                            Console.WriteLine("Baza danych została zbudowana pomyślnie.");
                            return 0;
                        }

                    case "export-scripts":
                        {
                            string connStr = GetArgValue(args, "--connection-string");
                            string outputDir = GetArgValue(args, "--output-dir");

                            ExportScripts(connStr, outputDir);
                            Console.WriteLine("Skrypty zostały wyeksportowane pomyślnie.");
                            return 0;
                        }

                    case "update-db":
                        {
                            string connStr = GetArgValue(args, "--connection-string");
                            string scriptsDir = GetArgValue(args, "--scripts-dir");

                            UpdateDatabase(connStr, scriptsDir);
                            Console.WriteLine("Baza danych została zaktualizowana pomyślnie.");
                            return 0;
                        }

                    default:
                        Console.WriteLine($"Nieznane polecenie: {command}");
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Błąd: " + ex.Message);
                return -1;
            }
        }

        private static string GetArgValue(string[] args, string name)
        {
            int idx = Array.IndexOf(args, name);
            if (idx == -1 || idx + 1 >= args.Length)
                throw new ArgumentException($"Brak wymaganego parametru {name}");
            return args[idx + 1];
        }

        /// <summary>
        /// Buduje nową bazę danych Firebird 5.0 na podstawie skryptów.
        /// </summary>
        public static void BuildDatabase(string databaseDirectory, string scriptsDirectory)
        {
            FbConnectionStringBuilder builder = new()
            {
                DataSource = "localhost",
                UserID = "SYSDBA",
                Password = "MASTERKEY",
                Database = $@"{databaseDirectory}\database.fdb",
                ServerType = FbServerType.Default
            };

            try
            {
                FbConnection.CreateDatabase(builder.ConnectionString);
                Console.WriteLine("Database created!");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
            }

            var files = Directory.GetFiles(scriptsDirectory, "*.sql");
            var scripts = new List<string>();

            foreach (var file in files)
            {
                scripts.Add(File.ReadAllText(file));
            }

            var createTableScripts = scripts.Where(x => x.Replace(" ", "").Contains("CREATETABLE", StringComparison.InvariantCultureIgnoreCase));
            var createProcedureScripts = scripts.Where(x => x.Replace(" ", "").Contains("CREATEPROCEDURE", StringComparison.InvariantCultureIgnoreCase));
            var createDomainScripts = scripts.Where(x => x.Replace(" ", "").Contains("CREATEDOMAIN", StringComparison.InvariantCultureIgnoreCase));

            var sortedScripts = new List<string>();
            sortedScripts.AddRange(createDomainScripts);
            sortedScripts.AddRange(createTableScripts);
            sortedScripts.AddRange(createProcedureScripts);

            var connection = new FbConnection(builder.ConnectionString);
            connection.Open();

            foreach (var script in sortedScripts)
            {
                try
                {
                    var command = new FbCommand(script, connection);
                    command.ExecuteNonQuery();

                    Console.WriteLine(script);
                    Console.WriteLine("Success!");
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(script);
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.WriteLine();
                }
            }

            connection.Close();
        }

        /// <summary>
        /// Generuje skrypty metadanych z istniejącej bazy danych Firebird 5.0.
        /// </summary>
        public static void ExportScripts(string connectionString, string outputDirectory)
        {
            // TODO:
            // 1) Połącz się z bazą danych przy użyciu connectionString.
            // 2) Pobierz metadane domen, tabel (z kolumnami) i procedur.
            // 3) Wygeneruj pliki .sql / .json / .txt w outputDirectory.
            throw new NotImplementedException();
        }

        /// <summary>
        /// Aktualizuje istniejącą bazę danych Firebird 5.0 na podstawie skryptów.
        /// </summary>
        public static void UpdateDatabase(string connectionString, string scriptsDirectory)
        {
            var files = Directory.GetFiles(scriptsDirectory, "*.sql");
            var scripts = new List<string>();

            foreach (var file in files)
            {
                scripts.Add(File.ReadAllText(file));
            }

            var alterTableScripts = scripts.Where(x => x.Replace(" ", "").Contains("ALTERTABLE", StringComparison.InvariantCultureIgnoreCase));
            var alterProcedureScripts = scripts.Where(x =>
                x.Replace(" ", "").Contains("ALTERPROCEDURE", StringComparison.InvariantCultureIgnoreCase) ||
                x.Replace(" ", "").Contains("CREATEORALTERPROCEDURE", StringComparison.InvariantCultureIgnoreCase));
            var alterDomainScripts = scripts.Where(x => x.Replace(" ", "").Contains("ALTERDOMAIN", StringComparison.InvariantCultureIgnoreCase));

            var sortedScripts = new List<string>();
            sortedScripts.AddRange(alterDomainScripts);
            sortedScripts.AddRange(alterTableScripts);
            sortedScripts.AddRange(alterProcedureScripts);

            var connection = new FbConnection(connectionString);
            connection.Open();

            foreach (var script in sortedScripts)
            {
                try
                {
                    var command = new FbCommand(script, connection);
                    command.ExecuteNonQuery();

                    Console.WriteLine(script);
                    Console.WriteLine("Success!");
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(script);
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.WriteLine();
                }
            }

            connection.Close();
        }
    }
}
