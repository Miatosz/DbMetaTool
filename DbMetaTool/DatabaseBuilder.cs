using FirebirdSql.Data.FirebirdClient;

namespace DbMetaTool;

public static class DatabaseBuilder
{
    public static void BuildDatabase(string databaseDirectory, string scriptsDirectory)
    {
        if (!Directory.Exists(databaseDirectory)) 
            Directory.CreateDirectory(databaseDirectory);
        
        if (!Directory.Exists(scriptsDirectory)) 
            throw new DirectoryNotFoundException("Katalog ze skryptami nie istnieje: " + scriptsDirectory);

        string dbFile = Path.Combine(databaseDirectory, "database.fdb");
        
        if (File.Exists(dbFile)) 
            throw new InvalidOperationException("Plik bazy danych juz istnieje: " + dbFile);

        var csBuilder = new FbConnectionStringBuilder
        {
            Database = dbFile,
            DataSource = "localhost",
            UserID = "SYSDBA",
            Password = "masterkey",
            Charset = "UTF8",
            ServerType = FbServerType.Default
        };
        
        Console.WriteLine("Tworzenie bazy danych: " + dbFile);
        FbConnection.CreateDatabase(csBuilder.ToString());

        var errorList = ScriptExecutor.ExecuteScripts(csBuilder.ToString(), scriptsDirectory);

        ReportCreator.PrintReport(errorList);

    }
}