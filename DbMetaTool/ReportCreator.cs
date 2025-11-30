namespace DbMetaTool;

public class ReportCreator
{
    public static void PrintReport(List<(string File, string Error)> errorList)
    {
        if (errorList.Count == 0)
        {
            Console.WriteLine("Wszystkie skrypty zostaly poprawnie wygenerowane.");
        }
        else
        {
            Console.WriteLine("\nERROR REPORT");
            foreach (var err in errorList)
            {
                Console.WriteLine($"Plik: {err.File} - Error: {err.Error}");
            }
        }
    }
}