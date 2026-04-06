using System.Data;
using Npgsql;

namespace Infrastructure.Data;

public class ApplicationDbContext
{
    private readonly string connectionString = "Host=localhost;Port=5432;Database=Test;Username=postgres;Password=maruf500507205";
    public IDbConnection Connection()=>new NpgsqlConnection(connectionString);
}
