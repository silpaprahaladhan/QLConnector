using System;

namespace QLConnector.Models
{
    public class SavedQueryModel
    {
        public int Id { get; set; }
        public string? ConnectionString { get; set; }
        public string? SqlQuery { get; set; }
        public string? SqlType { get; set; }
        public string? WhereClause { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
