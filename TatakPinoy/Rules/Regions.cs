namespace TatakPinoy.Rules;

/// <summary>A region from SRS Appendix A: its PSA code, name and island group.</summary>
public sealed record Region(string Code, string Name, IslandGroup IslandGroup);

/// <summary>
/// The fixed Philippine geography of SRS Appendix A: the 18 regions with their island groups,
/// and the 85-entry province-to-region map from docs/research/psgc-province-to-region.md
/// (PSA PSGC 3Q 2026). Names match exactly (ordinal, case-sensitive), because they come from
/// dropdowns and the seed CSVs.
/// </summary>
public static class Regions
{
    /// <summary>The 18 regions in Appendix A order.</summary>
    public static IReadOnlyList<Region> All { get; } =
    [
        new("NCR", "National Capital Region", IslandGroup.Luzon),
        new("CAR", "Cordillera Administrative Region", IslandGroup.Luzon),
        new("I", "Ilocos Region", IslandGroup.Luzon),
        new("II", "Cagayan Valley", IslandGroup.Luzon),
        new("III", "Central Luzon", IslandGroup.Luzon),
        new("IV-A", "CALABARZON", IslandGroup.Luzon),
        new("MIMAROPA", "MIMAROPA Region", IslandGroup.Luzon),
        new("V", "Bicol Region", IslandGroup.Luzon),
        new("VI", "Western Visayas", IslandGroup.Visayas),
        new("VII", "Central Visayas", IslandGroup.Visayas),
        new("VIII", "Eastern Visayas", IslandGroup.Visayas),
        new("NIR", "Negros Island Region", IslandGroup.Visayas),
        new("IX", "Zamboanga Peninsula", IslandGroup.Mindanao),
        new("X", "Northern Mindanao", IslandGroup.Mindanao),
        new("XI", "Davao Region", IslandGroup.Mindanao),
        new("XII", "SOCCSKSARGEN", IslandGroup.Mindanao),
        new("XIII", "Caraga", IslandGroup.Mindanao),
        new("BARMM", "Bangsamoro Autonomous Region in Muslim Mindanao", IslandGroup.Mindanao),
    ];

    // Province → region code, in the research table's order (by region, then name).
    private static readonly (string Province, string Region)[] ProvinceRows =
    [
        ("Metro Manila", "NCR"),
        ("Abra", "CAR"),
        ("Apayao", "CAR"),
        ("Benguet", "CAR"),
        ("Ifugao", "CAR"),
        ("Kalinga", "CAR"),
        ("Mountain Province", "CAR"),
        ("Ilocos Norte", "I"),
        ("Ilocos Sur", "I"),
        ("La Union", "I"),
        ("Pangasinan", "I"),
        ("Batanes", "II"),
        ("Cagayan", "II"),
        ("Isabela", "II"),
        ("Nueva Vizcaya", "II"),
        ("Quirino", "II"),
        ("Aurora", "III"),
        ("Bataan", "III"),
        ("Bulacan", "III"),
        ("Nueva Ecija", "III"),
        ("Pampanga", "III"),
        ("Tarlac", "III"),
        ("Zambales", "III"),
        ("Batangas", "IV-A"),
        ("Cavite", "IV-A"),
        ("Laguna", "IV-A"),
        ("Quezon", "IV-A"),
        ("Rizal", "IV-A"),
        ("Marinduque", "MIMAROPA"),
        ("Occidental Mindoro", "MIMAROPA"),
        ("Oriental Mindoro", "MIMAROPA"),
        ("Palawan", "MIMAROPA"),
        ("Romblon", "MIMAROPA"),
        ("Albay", "V"),
        ("Camarines Norte", "V"),
        ("Camarines Sur", "V"),
        ("Catanduanes", "V"),
        ("Masbate", "V"),
        ("Sorsogon", "V"),
        ("Aklan", "VI"),
        ("Antique", "VI"),
        ("Capiz", "VI"),
        ("Guimaras", "VI"),
        ("Iloilo", "VI"),
        ("Bohol", "VII"),
        ("Cebu", "VII"),
        ("Biliran", "VIII"),
        ("Eastern Samar", "VIII"),
        ("Leyte", "VIII"),
        ("Northern Samar", "VIII"),
        ("Samar", "VIII"),
        ("Southern Leyte", "VIII"),
        ("Negros Occidental", "NIR"),
        ("Negros Oriental", "NIR"),
        ("Siquijor", "NIR"),
        ("City of Isabela", "IX"),
        ("Sulu", "IX"),
        ("Zamboanga del Norte", "IX"),
        ("Zamboanga del Sur", "IX"),
        ("Zamboanga Sibugay", "IX"),
        ("Bukidnon", "X"),
        ("Camiguin", "X"),
        ("Lanao del Norte", "X"),
        ("Misamis Occidental", "X"),
        ("Misamis Oriental", "X"),
        ("Davao de Oro", "XI"),
        ("Davao del Norte", "XI"),
        ("Davao del Sur", "XI"),
        ("Davao Occidental", "XI"),
        ("Davao Oriental", "XI"),
        ("Cotabato", "XII"),
        ("Sarangani", "XII"),
        ("South Cotabato", "XII"),
        ("Sultan Kudarat", "XII"),
        ("Agusan del Norte", "XIII"),
        ("Agusan del Sur", "XIII"),
        ("Dinagat Islands", "XIII"),
        ("Surigao del Norte", "XIII"),
        ("Surigao del Sur", "XIII"),
        ("Basilan", "BARMM"),
        ("Lanao del Sur", "BARMM"),
        ("Maguindanao del Norte", "BARMM"),
        ("Maguindanao del Sur", "BARMM"),
        ("Special Geographic Area", "BARMM"),
        ("Tawi-Tawi", "BARMM"),
    ];

    private static readonly Dictionary<string, string> RegionByProvince =
        ProvinceRows.ToDictionary(r => r.Province, r => r.Region, StringComparer.Ordinal);

    private static readonly Dictionary<string, IslandGroup> GroupByRegion =
        All.ToDictionary(r => r.Code, r => r.IslandGroup, StringComparer.Ordinal);

    /// <summary>The 85 province names in dropdown order: by region, then by name.</summary>
    public static IReadOnlyList<string> Provinces { get; } = ProvinceRows.Select(r => r.Province).ToArray();

    public static bool IsProvince(string name) => RegionByProvince.ContainsKey(name);

    public static bool IsRegion(string code) => GroupByRegion.ContainsKey(code);

    /// <summary>The region code of a province. Throws for a name not on the list.</summary>
    public static string RegionOf(string province) =>
        RegionByProvince.TryGetValue(province, out var region)
            ? region
            : throw new ArgumentException($"'{province}' is not on the province list.", nameof(province));

    /// <summary>The island group of a region code. Throws for an unknown code.</summary>
    public static IslandGroup IslandGroupOf(string regionCode) =>
        GroupByRegion.TryGetValue(regionCode, out var group)
            ? group
            : throw new ArgumentException($"'{regionCode}' is not a region code.", nameof(regionCode));
}
