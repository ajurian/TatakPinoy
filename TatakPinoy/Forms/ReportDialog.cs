using System.Windows.Forms.Automation;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// "Report a suspected rebrand" (FR-28): which claim is false, the product's origin tag or the brand being
/// Filipino-owned, and a note for the Admin. [Send report] saves one Open report and closes with OK; anything that
/// stops it keeps the dialog open with every entry.
/// </summary>
public partial class ReportDialog : Form
{
    private readonly ReportRepository _reports;
    private readonly User _buyer;
    private readonly CatalogItem _item;

    public ReportDialog(CatalogItem item, User buyer, AppConfig config)
    {
        InitializeComponent();
        _item = item;
        _buyer = buyer;
        _reports = new ReportRepository(config.ConnectionString);

        Text = lblTitle.Text = InputChecks.ReportTitle;
        grpClaim.Text = InputChecks.ReportClaimGroup;
        rdoProduct.Text = InputChecks.ReportOriginTag(item.Name);
        rdoBrand.Text = InputChecks.ReportOwnership(item.BrandName);
        lblTagged.Text = InputChecks.ReportTagged(item.OriginTag, item.MadeIn);
        lblTagHelp.Text = InputChecks.ReportTagHelp;
        rdoProduct.AccessibleDescription = $"{lblTagged.Text}. {lblTagHelp.Text}";
        grpNote.Text = txtNote.AccessibleName = InputChecks.ReportNoteLabel;
        txtNote.MaxLength = FieldLimits.ReportNote;
        lblPrivate.Text = InputChecks.ReportPrivate;
        btnSend.Text = InputChecks.SendReport;
        lblStatus.Text = "";

        Theme.StyleSurface(this);
        Theme.StyleTitle(lblTitle);
        Theme.StyleHelp(lblTagHelp);
        Theme.StyleHelp(lblPrivate);
        Theme.StylePrimary(btnSend);
        Theme.StyleSecondary(btnCancel);
        Theme.ShowFieldError(lblNoteError, txtNote, null);
        ActiveControl = rdoProduct;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        WrapChoice(rdoProduct);
        WrapChoice(rdoBrand);
        FitHeight();
        CenterToParent();
    }

    // An AutoSize RadioButton never wraps, so a 100-character name gets its full width and as many lines as it needs.
    private void WrapChoice(RadioButton choice)
    {
        var width = flowClaim.ClientSize.Width;
        if (choice.GetPreferredSize(Size.Empty).Width <= width)
            return;
        var text = TextRenderer.MeasureText(choice.Text, choice.Font, new Size(width - LogicalToDeviceUnits(24), 0),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        choice.AutoSize = false;
        choice.MaximumSize = Size.Empty;
        choice.Size = new Size(width, text.Height + LogicalToDeviceUnits(Theme.Space1));
    }

    // Long names wrap, so the height follows the content.
    private void FitHeight() => ClientSize = new Size(ClientSize.Width,
        layoutMain.GetPreferredSize(new Size(ClientSize.Width, 0)).Height + flowFooter.Height);

    // "You already reported …" is about the other choice once the choice changes.
    private void rdoProduct_CheckedChanged(object? sender, EventArgs e) => lblStatus.Text = "";

    private void txtNote_TextChanged(object? sender, EventArgs e) => Theme.ShowFieldError(lblNoteError, txtNote, null);

    private void btnSend_Click(object? sender, EventArgs e)
    {
        lblStatus.Text = "";
        if (ReportRules.CheckNote(txtNote.Text) is { } problem)
        {
            Theme.ShowFieldError(lblNoteError, txtNote, problem);
            txtNote.Focus();
            return;
        }

        var onProduct = rdoProduct.Checked;
        btnSend.Enabled = false;
        UseWaitCursor = true;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
            var result = _reports.Send(_buyer.UserId, _item.BrandId, onProduct ? _item.ProductId : null, txtNote.Text,
                DateTime.Now);
            if (result == SendReportResult.Sent)
                DialogResult = DialogResult.OK;
            else
                ShowNotSent(InputChecks.AlreadyReported(onProduct ? _item.Name : _item.BrandName));
        }
        catch (SqlException)
        {
            ShowNotSent(InputChecks.SendReportFailed);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    // Disabling [Send report] moved focus away, so it goes back for another try.
    private void ShowNotSent(string message)
    {
        Theme.ShowStatus(lblStatus, message, failed: true);
        FitHeight();
        btnSend.Enabled = true;
        btnSend.Focus();
        lblStatus.AccessibilityObject.RaiseAutomationNotification(AutomationNotificationKind.Other,
            AutomationNotificationProcessing.MostRecent, message);
    }
}
