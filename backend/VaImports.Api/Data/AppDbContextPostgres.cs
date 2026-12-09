using Microsoft.EntityFrameworkCore;

namespace VaImports.Api.Data;

public class AppDbContextPostgres : AppDbContext
{
    public AppDbContextPostgres(
        DbContextOptions<AppDbContextPostgres> options)
        : base(options)
    {
    }
}