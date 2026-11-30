using TatakPinoy.Models;

namespace TatakPinoy.Forms;

/// <summary>The Buyer's main form. Change 3 builds the catalog here; change 4 adds [Cart (n)] and [My Orders].</summary>
public partial class BuyerMainForm : MainForm
{
    public BuyerMainForm(User user)
    {
        InitializeComponent();
        ShowHeader("Tatak Pinoy", user);
        Theme.StyleMuted(lblCatalogSoon);
    }
}
