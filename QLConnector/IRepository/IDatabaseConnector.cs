using QLConnector.Models;
using System.Data;

namespace QLConnector.Repository
{
    public interface IDatabaseConnector
    {
        Task<List<string>> GetTableNamesAsync(string connectionString);
        Task<DataTable> GetTableDataAsync(string connectionString, string tableName);
        //Task<List<Dictionary<string, object>>> RunCustomQueryAsync(string connectionString, List<string> tables, List<string> columns, string whereClause);
        Task<QueryResult> RunCustomQueryAsync(string connectionString, List<string> tables, List<string> columns, string whereClause);


    }
}
