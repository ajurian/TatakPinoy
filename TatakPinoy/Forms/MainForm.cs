using TatakPinoy.Models;

namespace TatakPinoy.Forms;

/// <summary>
/// What BuyerMainForm, SellerMainForm and AdminMainForm share (docs/ui-guidelines.md Section 7.1):
/// the blue header with the app name, the user's full name and [Log out] at the top-right corner
/// (FR-04), and the <see cref="LoggedOut"/> flag LoginForm reads when the form closes.
/// </summary>
public class MainForm : Form
{
    private readonly Panel pnlHeader = new();
    private readonly Label lblAppName = new();
    private readonly Label lblUserName = new();
    private readonly FlowLayoutPanel flowHeaderRight = new();
    private readonly Button btnLogOut = new();

    /// <summary>For the Designer only.</summary>
    public MainForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        MinimumSize = new Size(1280, 720);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(Theme.Space4, 0, Theme.Space3, 0),
            Margin = Padding.Empty,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblAppName.AutoSize = true;
        lblAppName.Anchor = AnchorStyles.Left;
        lblAppName.Name = "lblAppName";

        flowHeaderRight.AutoSize = true;
        flowHeaderRight.Anchor = AnchorStyles.Right;
        flowHeaderRight.FlowDirection = FlowDirection.RightToLeft;
        flowHeaderRight.WrapContents = false;
        flowHeaderRight.Margin = Padding.Empty;

        btnLogOut.Name = "btnLogOut";
        btnLogOut.Text = "Log out";
        btnLogOut.Margin = new Padding(Theme.Space2, 0, 0, 0);
        btnLogOut.Click += btnLogOut_Click;

        lblUserName.AutoSize = true;
        lblUserName.Anchor = AnchorStyles.Right;
        lblUserName.Name = "lblUserName";
        lblUserName.UseMnemonic = false; // a name like "Santos & Sons" keeps its "&"
        lblUserName.Margin = new Padding(Theme.Space2, 0, Theme.Space2, 0);

        // RightToLeft: the first control added sits rightmost, so [Log out] is the corner.
        flowHeaderRight.Controls.Add(btnLogOut);
        flowHeaderRight.Controls.Add(lblUserName);
        layout.Controls.Add(lblAppName, 0, 0);
        layout.Controls.Add(flowHeaderRight, 1, 0);
        pnlHeader.Controls.Add(layout);
        pnlHeader.Name = "pnlHeader";
        Controls.Add(pnlHeader);

        Theme.StyleSurface(this);
        Theme.StyleHeader(pnlHeader, lblAppName);
        Theme.StyleHeaderName(lblUserName);
        Theme.StyleHeaderButton(btnLogOut);
        ResumeLayout(false);
    }

    /// <summary>True once [Log out] closed the form; false when the close box did, which ends the app.</summary>
    public bool LoggedOut { get; private set; }

    /// <summary>
    /// Styles <paramref name="button"/> as a header button and puts it directly left of [Log out]. A button
    /// added later lands between the earlier one and [Log out]: Name · [Cart (n)] · [My Orders] · [Log out].
    /// </summary>
    protected void AddHeaderButton(Button button)
    {
        Theme.StyleHeaderButton(button);
        button.Anchor = AnchorStyles.Right;
        button.Margin = new Padding(Theme.Space2, 0, 0, 0);
        flowHeaderRight.Controls.Add(button);
        // RightToLeft: index 0 is [Log out] in the corner, so index 1 sits just left of it.
        flowHeaderRight.Controls.SetChildIndex(button, 1);
    }

    /// <summary>Sets the app name ("Tatak Pinoy — Seller"), the window title and the user's name.</summary>
    protected void ShowHeader(string appName, User user)
    {
        Text = appName;
        lblAppName.Text = appName;
        lblUserName.Text = user.FullName;
    }

    protected override void OnLoad(EventArgs e)
    {
        // The header must dock before the derived form's Fill content, which needs it last in z-order.
        pnlHeader.SendToBack();
        base.OnLoad(e);
    }

    private void btnLogOut_Click(object? sender, EventArgs e)
    {
        LoggedOut = true;
        Close();
    }
}
