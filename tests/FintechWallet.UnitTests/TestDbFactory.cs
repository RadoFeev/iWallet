using FintechWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FintechWallet.UnitTests;

internal static class TestDbFactory
{
    public static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new AppDbContext(options);
    }
}
