using DbMetaTool.Models.Dtos;
using FirebirdSql.Data.FirebirdClient;

namespace DbMetaTool;

public static class ScriptsExporter
{
    public static void ExportScripts(string connectionString, string outputDirectory)
    {
        if (!Directory.Exists(outputDirectory)) Directory.CreateDirectory(outputDirectory);

            using var conn = new FbConnection(connectionString);
            conn.Open();
            
            var domains = new List<ObjectDomain>();
            using (var cmd = new FbCommand(@"SELECT rdb$field_name FROM rdb$fields WHERE rdb$field_name NOT STARTING WITH 'RDB$'", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read()) domains.Add(new ObjectDomain { Name = reader.GetString(0).Trim() });
            }
            
            var tables = new List<ObjectTable>();
            using (var cmd = new FbCommand(
                       @"SELECT r.RDB$RELATION_NAME, rf.RDB$FIELD_NAME
                                FROM RDB$RELATIONS r
                                JOIN RDB$RELATION_FIELDS rf ON rf.RDB$RELATION_NAME = r.RDB$RELATION_NAME
                                WHERE r.RDB$SYSTEM_FLAG = 0
                                ORDER BY r.RDB$RELATION_NAME, rf.RDB$FIELD_POSITION", conn))
            using (var reader = cmd.ExecuteReader())
            {
                string currTable = null;
                ObjectTable table = null;
                while (reader.Read())
                {
                    string t = reader.GetString(0).Trim();
                    string field = reader.GetString(1).Trim();
                    if (currTable == null || currTable != t)
                    {
                        table = new ObjectTable { Name = t, Columns = new List<ObjectColumn>() };
                        tables.Add(table);
                        currTable = t;
                    }
                    table.Columns.Add(new ObjectColumn { Name = field });
                }
            }
            
            var procedures = new List<ObjectProcedure>();
            using (var cmd = new FbCommand(
                       @"SELECT RDB$PROCEDURE_NAME, RDB$PROCEDURE_SOURCE
                                 FROM RDB$PROCEDURES
                                 WHERE RDB$SYSTEM_FLAG = 0", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string name = reader.IsDBNull(0) ? null : reader.GetString(0).Trim();
                    string source = reader.IsDBNull(1) ? null : reader.GetString(1);

                    if (!string.IsNullOrEmpty(name))
                    {
                        if (string.IsNullOrWhiteSpace(source))
                        {
                            source = $"CREATE OR ALTER PROCEDURE {name} AS BEGIN END";
                        }
                        procedures.Add(new ObjectProcedure
                        {
                            Name = name,
                            Source = source
                        });
                    }
                }
            }
            
            FilesGenerator.GenerateFiles(domains, tables, procedures, outputDirectory);
    }
}