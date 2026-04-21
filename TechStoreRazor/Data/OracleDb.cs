using Oracle.ManagedDataAccess.Client;

namespace TechStoreRazor.Data
{
    public class OracleDb
    {
        private readonly string _connectionString;

        public OracleDb(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("OracleDb")!;
        }

        public OracleConnection GetConnection()
        {
            return new OracleConnection(_connectionString);
        }
    }
}