using QLConnector.Repository;

namespace QLConnector.Service
{
    public class ConnectorService
    {
        public IDatabaseConnector GetConnector(string dbType)
        {
            return dbType switch
            {
                "MySQL" => new MySqlConnectors(),
                "PostgreSQL" => new PostgreSqlConnector(),
                "SQLServer" => new SqlServerConnector(),
                _ => throw new NotSupportedException("Unsupported DB type")
            };
        }
    }
}
