namespace TatakPinoy.Rules;

/// <summary>
/// The most characters each text field accepts, equal to its NVARCHAR size in database/schema.sql
/// (FieldLimitsTests checks that), plus the password length range of the user-accounts spec.
/// </summary>
public static class FieldLimits
{
    public const int FullName = 100;
    public const int Email = 254;
    public const int BrandName = 100;
    public const int OwnerName = 100;
    public const int Story = 2000;
    public const int DtiBnNo = 30;
    public const int BirCorNo = 30;
    public const int StatusReason = 500;
    public const int ProductName = 100;
    public const int Description = 2000;
    public const int Materials = 200;
    public const int MadeIn = 60;
    public const int ShipAddress = 200;
    public const int ReviewText = 1000;
    public const int SellerReply = 500;
    public const int ReportNote = 1000;
    public const int PasswordMin = 8;
    public const int PasswordMax = 128;
}
