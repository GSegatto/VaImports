using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VaImports.Api.Data;

public class AppDbContextPostgresFactory
    : IDesignTimeDbContextFactory<AppDbContextPostgres>
{
    public AppDbContextPostgres CreateDbContext(string[] args)
    {
        const string connectionString =
            "Host=localhost;Port=5432;Database=VaImportsDesign;Username=postgres;Password=design";

        var options = new DbContextOptionsBuilder<AppDbContextPostgres>()
            .UseNpgsql(
                connectionString,
                npgsql => npgsql.MigrationsHistoryTable(
                    "__EFMigrationsHistoryPostgres"))
            .Options;

        return new AppDbContextPostgres(options);
    }
}