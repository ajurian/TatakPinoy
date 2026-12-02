using TatakPinoy.Data;
using TatakPinoy.Models;

namespace TatakPinoy.Forms;

/// <summary>
/// The Admin's main form (SRS Section 8). It opens on the Pending brands tab; Summary comes in change 9.
/// </summary>
public partial class AdminMainForm : MainForm
{
    public AdminMainForm(User user, AppConfig config)
    {
        InitializeComponent();
        ShowHeader("Tatak Pinoy — Admin", user);
        Theme.StyleMuted(lblSummarySoon);
        pendingBrandsTab.Initialize(config);
        reportsTab.Initialize(config);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        pendingBrandsTab.LoadPending();
    }

    private void tabControl_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabControl.SelectedTab == tabPendingBrands)
            pendingBrandsTab.LoadPending();
        else if (tabControl.SelectedTab == tabReports)
            reportsTab.LoadReports();
    }
}
