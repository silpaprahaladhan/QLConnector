namespace QLConnector.Models
{
    public class QueryResult
    {
        public string? Sql { get; set; }
        public List<Dictionary<string, object>> Data { get; set; }
    }

}
