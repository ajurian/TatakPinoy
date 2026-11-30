using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Forms;

namespace TatakPinoy;

internal static class Program
{
    private const string Title = "Tatak Pinoy";

    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        AppConfig config;
        try
        {
            config = AppConfig.Load(AppContext.BaseDirectory);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (!CanReachDatabase(config.ConnectionString))
        {
            MessageBox.Show(
                "Can't reach the TatakPinoy database. Rebuild it with:\n\n" +
                @"sqlcmd -S localhost -E -C -i database\create-and-seed.sql",
                Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // LoginForm lives for the whole run: closing it, or a main form's close box, ends the app.
        Application.Run(new LoginForm(config));
    }

    private static bool CanReachDatabase(string connectionString)
    {
        try
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            return true;
        }
        catch (SqlException)
        {
            return false;
        }
    }
}
