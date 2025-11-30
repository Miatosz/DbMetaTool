using DbMetaTool.Models.Dtos;

namespace DbMetaTool;

public static class FilesGenerator
{
    public static void GenerateFiles(List<ObjectDomain> domains, List<ObjectTable> tables, List<ObjectProcedure> procedures, string outputDir)
    {
        var filesToGenerate = new List<(string FileName, Func<string> ContentGenerator)>
        {
            ("domains.sql", () => SqlUtils.GenerateDomainsSql(domains)),
            ("tables.sql", () => SqlUtils.GenerateTablesSql(tables)),
            ("procedures.sql", () => SqlUtils.GenerateProceduresSql(procedures))
        };

        foreach (var (fileName, generator) in filesToGenerate)
        {
            try
            {
                string content = generator();
                File.WriteAllText(Path.Combine(outputDir, fileName), content);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Błąd podczas zapisu {fileName}: {ex.Message}");
            }
        }
    }
}
