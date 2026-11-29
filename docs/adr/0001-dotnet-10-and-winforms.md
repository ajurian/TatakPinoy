# .NET 10 and Windows Forms

The course requires a Windows Forms desktop app, so the UI is WinForms with no web, WPF or MAUI layer. The projects target `net10.0-windows` because .NET 10 is the current long-term-support release and .NET 8 support ended on November 10, 2026 (SRS NFR-01, v1.3).

## Considered Options

- **.NET 11.** It is the newest SDK on the build laptop, but it is a standard-term release. The .NET 11 SDK builds `net10.0-windows` projects fine, so keep the target at 10 even though the SDK is newer.
- **.NET Framework 4.8.** It still ships with Windows, but it has no current C# language features, no `Rfc2898DeriveBytes.Pbkdf2` one-shot API (NFR-04) and no SDK-style test project.
