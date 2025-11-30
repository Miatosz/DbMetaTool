namespace DbMetaTool.Models.Dtos;

public class ObjectTable
{
    public string Name { get; set; }
    public List<ObjectColumn> Columns { get; set; }
}