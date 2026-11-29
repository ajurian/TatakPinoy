using Microsoft.Data.SqlClient;
using TatakPinoy.Data;

namespace TatakPinoy.Tests.Data;

public sealed class AppConfigTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("tp-config-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private void WriteConfig(string json) => File.WriteAllText(Path.Combine(_dir, AppConfig.FileName), json);

    [Fact]
    public void Loads_the_connection_string()
    {
        WriteConfig("""{ "ConnectionStrings": { "TatakPinoy": "Server=localhost;Database=TatakPinoy;Integrated Security=True" } }""");

        var config = AppConfig.Load(_dir);

        Assert.Equal("Server=localhost;Database=TatakPinoy;Integrated Security=True", config.ConnectionString);
    }

    [Fact]
    public void Missing_file_names_the_file()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => AppConfig.Load(_dir));

        Assert.Contains("appsettings.json", ex.Message);
    }

    [Theory]
    [InlineData("""{ "ConnectionStrings": { "TatakPinoy": "" } }""")]
    [InlineData("""{ "ConnectionStrings": { } }""")]
    [InlineData("""{ }""")]
    [InlineData("not json")]
    public void Empty_key_or_broken_file_names_the_file(string json)
    {
        WriteConfig(json);

        var ex = Assert.Throws<InvalidOperationException>(() => AppConfig.Load(_dir));

        Assert.Contains("appsettings.json", ex.Message);
    }

    [Theory]
    [InlineData("Sever=localhost;Database=TatakPinoy;Integrated Security=True")]
    [InlineData("Server=localhost;Database=TatakPinoy;Connect Timeout=abc")]
    [InlineData("just some text")]
    public void Malformed_connection_string_names_the_file(string connectionString)
    {
        WriteConfig($$"""{ "ConnectionStrings": { "TatakPinoy": "{{connectionString}}" } }""");

        var ex = Assert.Throws<InvalidOperationException>(() => AppConfig.Load(_dir));

        Assert.Contains("appsettings.json", ex.Message);
    }

    [Fact]
    public void ForDatabase_changes_only_the_database_name()
    {
        WriteConfig("""{ "ConnectionStrings": { "TatakPinoy": "Server=localhost;Database=TatakPinoy;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5" } }""");
        var config = AppConfig.Load(_dir);

        var original = new SqlConnectionStringBuilder(config.ConnectionString);
        var test = new SqlConnectionStringBuilder(config.ForDatabase("TatakPinoy_Test"));

        Assert.Equal("TatakPinoy_Test", test.InitialCatalog);
        Assert.Equal(original.DataSource, test.DataSource);
        Assert.Equal(original.IntegratedSecurity, test.IntegratedSecurity);
        Assert.Equal(original.TrustServerCertificate, test.TrustServerCertificate);
        Assert.Equal(original.ConnectTimeout, test.ConnectTimeout);
    }

    [Fact]
    public void Shipped_config_points_at_the_demo_database_on_localhost()
    {
        var shipped = new SqlConnectionStringBuilder(AppConfig.Load(AppContext.BaseDirectory).ConnectionString);

        Assert.Equal("localhost", shipped.DataSource);
        Assert.Equal("TatakPinoy", shipped.InitialCatalog);
        Assert.True(shipped.IntegratedSecurity);
        Assert.True(shipped.TrustServerCertificate);
    }
}
