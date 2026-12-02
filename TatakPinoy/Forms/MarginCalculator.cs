using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// The Dashboard tab's margin calculator (FR-31, SRS Section 8): price, product cost and packaging cost in, the
/// Platform fee, Net profit and Margin % out on every keystroke. It uses no database and saves nothing.
/// </summary>
public partial class MarginCalculator : UserControl
{
    public MarginCalculator()
    {
        InitializeComponent();
        Theme.StyleHelp(lblHelp);
        foreach (var caption in new[] { lblFeeCaption, lblProfitCaption, lblMarginCaption })
            Theme.StyleMuted(caption);
        foreach (var value in new[] { lblFee, lblProfit, lblMargin })
        {
            Theme.StyleHeading(value);
            Theme.ShowLoss(value, false); // the same Text color Net profit returns to after a loss
        }
        Theme.ShowLoss(lblLoss, true);
        lblHelp.Text = InputChecks.MarginHelp;
        Recalculate();
    }

    private void txtPrice_TextChanged(object? sender, EventArgs e) => Recalculate();

    private void txtCost_TextChanged(object? sender, EventArgs e) => Recalculate();

    private void txtPackaging_TextChanged(object? sender, EventArgs e) => Recalculate();

    private void Recalculate()
    {
        var check = MarginChecks.Check(txtPrice.Text, txtCost.Text, txtPackaging.Text);
        Theme.ShowFieldError(lblPriceError, txtPrice, check.PriceError);
        Theme.ShowFieldError(lblCostError, txtCost, check.ProductCostError);
        Theme.ShowFieldError(lblPackagingError, txtPackaging, check.PackagingCostError);

        var loss = check.Result is { IsLoss: true };
        lblFee.Text = Theme.MoneyOrDash(check.Result?.PlatformFee);
        lblProfit.Text = Theme.MoneyOrDash(check.Result?.NetProfit);
        lblMargin.Text = Theme.Percent(check.Result?.MarginPercent);
        Theme.ShowLoss(lblProfit, loss);
        lblLoss.Text = loss ? InputChecks.LossAtThisPrice : "";
    }
}
