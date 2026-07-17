using System.Data;

namespace ProductManagement.Web.Data;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
