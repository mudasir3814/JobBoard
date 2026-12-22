using JobBoard.Api.Configuration;
using Microsoft.Extensions.Configuration;

public class ConfigurationTests
{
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
