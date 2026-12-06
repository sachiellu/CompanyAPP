using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CompanyAPP.Tests;

public class DashboardAuthTests : IClassFixture<DashboardAuthTests.Factory>
{
    private readonly Factory _factory;

    public DashboardAuthTests(Factory factory) => _factory = factory;

    [Fact]
    public async Task Stats_WithoutLogin_ShouldReturn401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/dashboard/stats");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AuthMe_WithoutLogin_ShouldReturn401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    public class Factory : WebApplicationFactory<Program>
    {
        static Factory()
        {
            Environment.SetEnvironmentVariable(
                "JwtSettings__Key",
                Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"));
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            var contentRoot = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "CompanyAPP"));
            if (Directory.Exists(contentRoot))
                builder.UseContentRoot(contentRoot);
        }
    }
}
