using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// The "Origin card" dialog (US06-O1, FR-34): the card with today's status in monospace, the note that a
/// printed card shows its own date, and [Close]. It takes only the card text, so it touches nothing on
/// the form that opened it.
/// </summary>
public partial class OriginCardDialog : Form
{
    public OriginCardDialog(string cardText)
    {
        InitializeComponent();
        Theme.StyleSurface(this);
        Theme.StyleTitle(lblTitle);
        lblCard.Font = Theme.Mono;
        lblCard.Text = cardText;
        lblNote.Text = InputChecks.OriginCardTodayNote;
        Theme.StyleHelp(lblNote);
        Theme.StylePrimary(btnClose);
    }
}
