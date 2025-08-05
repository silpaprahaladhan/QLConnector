namespace QLConnector.Models
{
    public class CustomQueryInput : ConnectionInput
    {
        public List<string>? Tables { get; set; }
        public List<string>? Columns { get; set; }
        public string? WhereClause { get; set; }
    }
}
