using System.Text;
using DbMetaTool.Models.Dtos;

namespace DbMetaTool;

static class SqlUtils
{
    public static IEnumerable<string> SplitSqlStatements(string sql)
    {
        if (string.IsNullOrEmpty(sql))
            yield break;

        sql = sql.Replace("\r\n", "\n").Replace("\r", "\n");

        if (sql.Length > 0 && sql[0] == '\uFEFF') sql = sql.Substring(1);

        var lines = sql.Split('\n');
        var sb = new StringBuilder();


        string terminator = ";";
        bool insideCustomTerminator = false;

        foreach (var raw in lines)
        {
            var line = raw; 
            var trimmed = line.Trim();


            if (trimmed.StartsWith("SET TERM", StringComparison.OrdinalIgnoreCase))
            {
                var parts = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    var newTok = parts[2];
                    newTok = newTok.Trim();

                    if (newTok == ";")
                    {
                        terminator = ";";
                        insideCustomTerminator = false;
                    }
                    else
                    {
                        terminator = newTok;
                        insideCustomTerminator = true;
                    }
                }
                
                if (sb.Length > 0)
                {
                    var stmt = sb.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(stmt))
                        yield return stmt;
                    sb.Clear();
                }
                continue;
            }
            
            sb.AppendLine(line);
            
            var trimmedEnd = trimmed;
            if (terminator != ";")
            {
                if (trimmedEnd.EndsWith(terminator))
                {
                    var full = sb.ToString();
                    int idx = full.LastIndexOf(terminator, StringComparison.Ordinal);
                    if (idx >= 0)
                    {
                        var withoutTerm = full.Substring(0, idx).TrimEnd();
                        if (!withoutTerm.EndsWith(";"))
                            withoutTerm += ";";
                        yield return withoutTerm;
                    }
                    else
                    {
                        yield return sb.ToString().Trim();
                    }

                    sb.Clear();
                    continue;
                }
            }
            else
            {
                if (trimmedEnd.EndsWith(";"))
                {
                    var stmt = sb.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(stmt))
                        yield return stmt;
                    sb.Clear();
                }
            }
        }

        if (sb.Length > 0)
        {
            var last = sb.ToString().Trim();
            if (!string.IsNullOrWhiteSpace(last))
                yield return last;
        }
    }
    
    public static string GenerateDomainsSql(List<ObjectDomain> domains)
    {
        var sb = new StringBuilder();

        foreach (var d in domains)
        {
            sb.AppendLine($"CREATE DOMAIN {d.Name} AS VARCHAR(50);");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    public static string GenerateTablesSql(List<ObjectTable> tables)
    {
        var sb = new StringBuilder();

        foreach (var t in tables)
        {
            sb.AppendLine($"CREATE TABLE {t.Name} (");

            for (int i = 0; i < t.Columns.Count; i++)
            {
                sb.Append("    " + t.Columns[i].Name + " VARCHAR(50)");
                sb.AppendLine(i < t.Columns.Count - 1 ? "," : "");
            }

            sb.AppendLine(");");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    public static string GenerateProceduresSql(List<ObjectProcedure> procedures)
    {
        var sb = new StringBuilder();

        foreach (var p in procedures)
        {
            if (!string.IsNullOrEmpty(p.Source))
            {
                sb.AppendLine("SET TERM ^ ;");
                sb.AppendLine(p.Source.Trim());
                sb.AppendLine("^");
                sb.AppendLine("SET TERM ; ^");
                sb.AppendLine();
            }
        }

        return sb.ToString();
    }

}