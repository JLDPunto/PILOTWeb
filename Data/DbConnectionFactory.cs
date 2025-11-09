using Microsoft.Data.SqlClient;

using System.Data;

namespace PILOTWeb.Data
{
  public interface IDbConnectionFactory
  {
    IDbConnection CreateConnection();
  }

  public class SqlDbConnectionFactory : IDbConnectionFactory
  {
    private readonly IConfiguration _config;
    public SqlDbConnectionFactory(IConfiguration config) => _config = config;
    public IDbConnection CreateConnection() => new SqlConnection(_config.GetConnectionString("DefaultConnection"));
  }
}
