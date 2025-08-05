using MySql.Data.MySqlClient;
using Npgsql;
using QLConnector.Models;
using System.Data;

namespace QLConnector.Repository
{
    public class PostgreSqlConnector : IDatabaseConnector
    {
        public async Task<List<string>> GetTableNamesAsync(string connectionString)
        {
            var tables = new List<string>();
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();
            var schema = connection.GetSchema("Tables");
            foreach (DataRow row in schema.Rows)
            {
                tables.Add(row["table_name"].ToString());
            }
            return tables;
        }

        public async Task<DataTable> GetTableDataAsync(string connectionString, string tableName)
        {
            var dataTable = new DataTable();
            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();
            var cmd = new NpgsqlCommand($"SELECT * FROM \"{tableName}\"", connection);
            using var adapter = new NpgsqlDataAdapter(cmd);
            adapter.Fill(dataTable);
            return dataTable;
        }


public async Task<QueryResult> RunCustomQueryAsync(string connectionString, List<string> tables, List<string> columns, string whereClause)
    {
        var results = new List<Dictionary<string, object>>();
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        string selectCols = string.Join(", ", columns);
        string fromTables = string.Join(", ", tables.Select(t => $"\"{t}\"")); // Quote table names
        string where = string.IsNullOrWhiteSpace(whereClause) ? "" : $"WHERE {whereClause}";

        string sql = $"SELECT {selectCols} FROM {fromTables} {where}";

        using var cmd = new NpgsqlCommand(sql, connection);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            results.Add(row);
        }

        return new QueryResult
        {
            Sql = sql,
            Data = results
        };
    }


}
}
