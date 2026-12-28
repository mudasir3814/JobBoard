using JobBoard.Api.Configuration;
using Microsoft.Extensions.Configuration;

public class ConfigurationTests
{
    // T169 PN01 — preserve the concurrent bookmark pool budget and operator overrides.
    [Theory]
    [InlineData("", 32)]
    [InlineData(";Maximum Pool Size=17", 17)]
    public void PoolLimitRespectsExplicitConfiguration(string suffix, int expected)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>
        {
            ["ConnectionStrings:JobBoard"] = "Host=localhost;Username=demo;Database=demo;Password=fixture" + suffix,
            ["Cors:AllowedOrigins:0"] = "https://localhost:5173"
        }).Build();
        var options = PlatformOptions.Read(config);
        Assert.Equal(expected, new Npgsql.NpgsqlConnectionStringBuilder(options.Database).MaxPoolSize);
    }

    [Fact]
    public void NoDatabasePasswordIsRejected()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>
        {
            ["ConnectionStrings:JobBoard"] = "Host=localhost;Username=demo;Database=demo",
            ["Cors:AllowedOrigins:0"] = "https://localhost:5173"
        }).Build();
        Assert.Throws<InvalidOperationException>(() => PlatformOptions.Read(config));
    }
}
