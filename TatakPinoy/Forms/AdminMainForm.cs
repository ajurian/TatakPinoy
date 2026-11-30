using TatakPinoy.Data;
using TatakPinoy.Models;

namespace TatakPinoy.Forms;

/// <summary>
/// The Admin's main form (SRS Section 8). It opens on the Pending brands tab; Reports and Summary
/// come in changes 8 and 9.
/// </summary>
public partial class AdminMainForm : MainForm
{
    private readonly AppConfig _config;

    public AdminMainForm(User user, AppConfig config)
    {
        InitializeComponent();
        _config = config;
        ShowHeader("Tatak Pinoy — Admin", user);
        foreach (var soon in new[] { lblReportsSoon, lblSummarySoon })
            Theme.StyleMuted(soon);
    }

    private void tabControl_SelectedIndexChanged(object? sender, EventArgs e)
    {
    }
}
