using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>
/// Reads and writes Brands with parameterized SQL (ADR-0002, NFR-04). It is the only writer of
/// Brands, so it derives Region from Province on every write and the two can't disagree (SRS
/// Section 9). Every status write is guarded on the status the caller last saw.
/// </summary>
public sealed class BrandRepository(string connectionString)
{
    private const string Columns = """
        BrandId, SellerUserId, BrandName, OwnerName, Province, Region, Story, LogoPath, DtiBnNo, BirCorNo,
        ProofImagePath, OwnerIdImagePath, Status, StatusReason, SubmittedAt, ReviewedAt
        """;

    /// <summary>The Seller's one Brand, or null when they have none yet.</summary>
    public Brand? FindBySeller(int sellerUserId)
    {
        using var connection = Open();
        using var command = new SqlCommand($"SELECT {Columns} FROM Brands WHERE SellerUserId = @seller", connection);
        command.Parameters.Add("@seller", SqlDbType.Int).Value = sellerUserId;
        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    /// <summary>The Brand with this id, or null. The product page re-checks the brand with it (FR-16).</summary>
    public Brand? FindById(int brandId)
    {
        using var connection = Open();
        using var command = new SqlCommand($"SELECT {Columns} FROM Brands WHERE BrandId = @id", connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = brandId;
        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    /// <summary>
    /// Inserts a first submission as Pending with SubmittedAt = <paramref name="now"/>. Returns the new
    /// BrandId, or null when the Seller already has a Brand (the unique SellerUserId refused it).
    /// </summary>
    public int? Insert(int sellerUserId, BrandProfile profile, DateTime now)
    {
        using var connection = Open();
        using var command = new SqlCommand("""
            INSERT INTO Brands (SellerUserId, BrandName, OwnerName, Province, Region, Story, LogoPath, DtiBnNo,
                                BirCorNo, ProofImagePath, OwnerIdImagePath, Status, StatusReason, SubmittedAt)
            OUTPUT INSERTED.BrandId
            VALUES (@seller, @brandName, @ownerName, @province, @region, @story, @logo, @dti,
                    @bir, @proof, @ownerId, @pending, NULL, @now)
            """, connection);
        command.Parameters.Add("@seller", SqlDbType.Int).Value = sellerUserId;
        command.Parameters.Add("@pending", SqlDbType.NVarChar).Value = BrandStatus.Pending.ToString();
        AddProfile(command, profile);
        command.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;

        try
        {
            return (int)command.ExecuteScalar();
        }
        catch (SqlException ex) when (SqlErrors.IsUniqueViolation(ex))
        {
            return null;
        }
    }

    /// <summary>
    /// Writes every profile field and the derived region, only while the Brand's status is still
    /// <paramref name="expected"/>. A submission also sets Pending, SubmittedAt = <paramref name="now"/>
    /// and clears StatusReason. Returns false when the status had changed and nothing was written.
    /// </summary>
    public bool Update(int brandId, BrandStatus expected, BrandProfile profile, BrandSave save, DateTime now)
    {
        using var connection = Open();
        using var command = new SqlCommand($"""
            UPDATE Brands
            SET BrandName = @brandName, OwnerName = @ownerName, Province = @province, Region = @region,
                Story = @story, LogoPath = @logo, DtiBnNo = @dti, BirCorNo = @bir,
                ProofImagePath = @proof, OwnerIdImagePath = @ownerId
                {(save.IsSubmission ? ", Status = @pending, SubmittedAt = @now, StatusReason = NULL" : "")}
            WHERE BrandId = @id AND Status = @expected
            """, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = brandId;
        command.Parameters.Add("@expected", SqlDbType.NVarChar).Value = expected.ToString();
        command.Parameters.Add("@pending", SqlDbType.NVarChar).Value = BrandStatus.Pending.ToString();
        AddProfile(command, profile);
        command.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
        return command.ExecuteNonQuery() == 1;
    }

    /// <summary>Every Pending Brand, oldest submission first (US02-D1).</summary>
    public IReadOnlyList<Brand> ListPending()
    {
        using var connection = Open();
        using var command = new SqlCommand(
            $"SELECT {Columns} FROM Brands WHERE Status = @pending ORDER BY SubmittedAt, BrandId", connection);
        command.Parameters.Add("@pending", SqlDbType.NVarChar).Value = BrandStatus.Pending.ToString();
        using var reader = command.ExecuteReader();
        var brands = new List<Brand>();
        while (reader.Read())
            brands.Add(Read(reader));
        return brands;
    }

    /// <summary>
    /// Stores an Admin decision's status and reason with ReviewedAt = <paramref name="now"/>, only while
    /// the Brand's status is still <paramref name="expected"/>. Returns false when nothing changed.
    /// </summary>
    public bool ApplyDecision(int brandId, BrandStatus expected, BrandStatusChange change, DateTime now)
    {
        using var connection = Open();
        return ApplyDecision(connection, null, brandId, expected, change, now);
    }

    /// <summary>The same guarded write, inside ReportService's transaction when one is given (ADR-0002).</summary>
    public static bool ApplyDecision(SqlConnection connection, SqlTransaction? transaction, int brandId,
                                     BrandStatus expected, BrandStatusChange change, DateTime now)
    {
        using var command = new SqlCommand("""
            UPDATE Brands
            SET Status = @status, StatusReason = @reason, ReviewedAt = @now
            WHERE BrandId = @id AND Status = @expected
            """, connection, transaction);
        command.Parameters.Add("@status", SqlDbType.NVarChar).Value = change.Status.ToString();
        command.Parameters.Add("@reason", SqlDbType.NVarChar).Value = (object?)change.Reason ?? DBNull.Value;
        command.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
        command.Parameters.Add("@id", SqlDbType.Int).Value = brandId;
        command.Parameters.Add("@expected", SqlDbType.NVarChar).Value = expected.ToString();
        return command.ExecuteNonQuery() == 1;
    }

    /// <summary>The Seller-editable fields of a saved Brand, as BrandStatusRules compares them.</summary>
    public static BrandProfile ProfileOf(Brand brand) => new(
        brand.BrandName, brand.OwnerName, brand.Province, brand.Story, brand.LogoPath,
        brand.DtiBnNo, brand.BirCorNo, brand.ProofImagePath, brand.OwnerIdImagePath);

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    // Text is stored trimmed, the logo as NULL when there is none, and the region from the province.
    // Text parameters carry no Size: a fixed size would make SqlClient truncate silently, while without
    // one SQL Server refuses an over-long value and the save fails visibly.
    private static void AddProfile(SqlCommand command, BrandProfile p)
    {
        var province = p.Province.Trim();
        var logo = string.IsNullOrWhiteSpace(p.LogoPath) ? null : p.LogoPath.Trim();
        command.Parameters.Add("@brandName", SqlDbType.NVarChar).Value = p.BrandName.Trim();
        command.Parameters.Add("@ownerName", SqlDbType.NVarChar).Value = p.OwnerName.Trim();
        command.Parameters.Add("@province", SqlDbType.NVarChar).Value = province;
        command.Parameters.Add("@region", SqlDbType.NVarChar).Value = Regions.RegionOf(province);
        command.Parameters.Add("@story", SqlDbType.NVarChar).Value = p.Story.Trim();
        command.Parameters.Add("@logo", SqlDbType.NVarChar).Value = (object?)logo ?? DBNull.Value;
        command.Parameters.Add("@dti", SqlDbType.NVarChar).Value = p.DtiBnNo.Trim();
        command.Parameters.Add("@bir", SqlDbType.NVarChar).Value = p.BirCorNo.Trim();
        command.Parameters.Add("@proof", SqlDbType.NVarChar).Value = p.ProofImagePath.Trim();
        command.Parameters.Add("@ownerId", SqlDbType.NVarChar).Value = p.OwnerIdImagePath.Trim();
    }

    private static Brand Read(SqlDataReader r) => new()
    {
        BrandId = r.GetInt32(0),
        SellerUserId = r.GetInt32(1),
        BrandName = r.GetString(2),
        OwnerName = r.GetString(3),
        Province = r.GetString(4),
        Region = r.GetString(5),
        Story = r.GetString(6),
        LogoPath = r.IsDBNull(7) ? null : r.GetString(7),
        DtiBnNo = r.GetString(8),
        BirCorNo = r.GetString(9),
        ProofImagePath = r.GetString(10),
        OwnerIdImagePath = r.GetString(11),
        Status = Enum.Parse<BrandStatus>(r.GetString(12)),
        StatusReason = r.IsDBNull(13) ? null : r.GetString(13),
        SubmittedAt = r.GetDateTime(14),
        ReviewedAt = r.IsDBNull(15) ? null : r.GetDateTime(15),
    };
}
