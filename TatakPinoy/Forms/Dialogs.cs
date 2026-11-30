namespace TatakPinoy.Forms;

/// <summary>
/// The small dialogs a TaskDialog can't show, built in code (docs/ui-guidelines.md Section 11.4).
/// Change 4 adds ShowOriginCard here.
/// </summary>
internal static class Dialogs
{
    /// <summary>
    /// The full-size image dialog (US02-O1): the image Zoom-scaled inside 900 × 700, its caption and
    /// [Close]. Esc closes it. A missing or unreadable file shows "Image file not found".
    /// </summary>
    public static void ShowImage(IWin32Window owner, string fullPath, string caption)
    {
        using var dialog = new Form();
        dialog.SuspendLayout();
        dialog.AutoScaleDimensions = new SizeF(7F, 17F);
        dialog.AutoScaleMode = AutoScaleMode.Font;
        dialog.ClientSize = new Size(900, 700);
        dialog.Text = caption;
        dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
        dialog.StartPosition = FormStartPosition.CenterParent;
        dialog.MinimizeBox = false;
        dialog.MaximizeBox = false;
        dialog.ShowInTaskbar = false;
        dialog.ShowIcon = false;
        Theme.StyleSurface(dialog);
        ScreenFit.Attach(dialog); // the image is Zoom-scaled, so a smaller dialog just shows it smaller

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(Theme.Space3),
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblCaption = new Label { AutoSize = true, Text = caption, Margin = new Padding(0, 0, 0, Theme.Space2) };
        Theme.StyleHeading(lblCaption);

        var slot = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        var picture = new PictureBox { Dock = DockStyle.Fill, AccessibleName = caption };
        Theme.StyleImageSlot(picture);
        var lblMissing = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
        Theme.StyleMuted(lblMissing);
        Theme.StylePage(lblMissing);
        slot.Controls.Add(lblMissing);
        slot.Controls.Add(picture);

        var btnClose = new Button { Text = "Close", Anchor = AnchorStyles.Right, Margin = new Padding(0, Theme.Space3, 0, 0) };
        Theme.StylePrimary(btnClose);
        btnClose.Click += (_, _) => dialog.Close();

        layout.Controls.Add(lblCaption, 0, 0);
        layout.Controls.Add(slot, 0, 1);
        layout.Controls.Add(btnClose, 0, 2);
        dialog.Controls.Add(layout);
        dialog.AcceptButton = btnClose;
        dialog.CancelButton = btnClose;
        dialog.ResumeLayout(false);

        // lblMissing was added first, so it sits on top of the picture while it is visible.
        ImageFiles.ShowIn(picture, lblMissing, fullPath);

        dialog.FormClosed += (_, _) => ImageFiles.Replace(picture, null);
        dialog.ShowDialog(owner);
    }
}
