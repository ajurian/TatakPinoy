namespace TatakPinoy.Rules;

/// <summary>What a Rebrand report needs (FR-28).</summary>
public static class ReportRules
{
    /// <summary>The message beside the Buyer's note, or null when it can be sent.</summary>
    public static string? CheckNote(string? note) =>
        InputChecks.Text(note, FieldLimits.ReportNote, InputChecks.EnterReportNote);
}
