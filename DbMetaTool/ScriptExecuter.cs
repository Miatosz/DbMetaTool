using FirebirdSql.Data.FirebirdClient;

namespace DbMetaTool;

public static class ScriptExecutor
    {
        public static List<(string File, string Error)> ExecuteScripts(string connectionString, string scriptsFolder)
        {
            var errorList = new List<(string File, string Error)>();
            var domainFiles = Directory.GetFiles(scriptsFolder, "*domains*.sql");
            var tableFiles = Directory.GetFiles(scriptsFolder, "*tables*.sql");
            var procedureFiles = Directory.GetFiles(scriptsFolder, "*procedures*.sql");
            var files = domainFiles.Concat(tableFiles).Concat(procedureFiles).ToArray();

            using var conn = new FbConnection(connectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                foreach (var file in files)
                {
                    string content = File.ReadAllText(file);
                    foreach (var stmt in SqlUtils.SplitSqlStatements(content))
                    {
                        var trimmed = stmt.Trim();
                        if (string.IsNullOrEmpty(trimmed)) 
                            continue;
                        using var cmd = new FbCommand(trimmed, conn, transaction);
                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch (FbException ex) when (ex.Message.Contains("already exists"))
                        {
                            Console.WriteLine($"Pomijanie obecnie istniejacego obiektu w {file}");
                        }
                        catch (FbException ex) when (ex.Message.Contains("violation of PRIMARY or UNIQUE KEY"))
                        {
                            Console.WriteLine($"Pomijanie obecnie istniejacego obiektu w {file}");
                        }
                        catch (Exception ex)
                        {
                            errorList.Add((file, ex.Message));
                            Console.Error.WriteLine($"Blad w {file}: {ex.Message}");
                        }
                    }
                }

                if (errorList.Count > 0)
                {
                    transaction.Rollback();
                    Console.WriteLine("Wykryto blad, transakcja wycofana.");
                }
                else transaction.Commit();
            }
            catch
            {
                transaction.Rollback(); 
                throw;
            }

            return errorList;
        }
    }