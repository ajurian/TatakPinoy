namespace TatakPinoy.Rules;

/// <summary>
/// The Seller-editable fields of a Brand (FR-05). Image fields hold the stored relative path, or the
/// source file path of a newly chosen image until BrandService copies it. Region is not here: the
/// repository derives it from the province (SRS Section 9).
/// </summary>
public sealed record BrandProfile(string BrandName, string OwnerName, string Province, string Story,
                                  string? LogoPath, string DtiBnNo, string BirCorNo,
                                  string ProofImagePath, string OwnerIdImagePath);
