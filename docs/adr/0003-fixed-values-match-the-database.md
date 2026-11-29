# Fixed values match the database CHECK constraints exactly

Every column with listed values has a CHECK constraint holding the SRS text exactly (SRS Section 9). The C# side uses that same text, so a value never needs translating between layers and a typo fails loudly at insert time.

- **Status-like lists are enums whose member names equal the database values**: `Role`, `BrandStatus`, `OrderStatus`, `PaymentStatus`, `PaymentMethod`, `ReportStatus` and `AdminAction`. Repositories write `value.ToString()` and read with `Enum.Parse`. Renaming a member is therefore a schema change.
- **`OriginTag` is an enum (`PhMade`, `PhDesigned`, `DisclosedImport`) with one two-way mapping** to "PH-Made", "PH-Designed" and "Disclosed Import". It is an enum because business rules branch on it (the Made-in rules and the origin card text), and the SRS text isn't a legal C# name. That mapping is the only place the spellings differ.
- **Category and Region are fixed string lists in code** holding the Appendix A text ("Bags & Accessories", "IV-A"). No logic branches on a category, and regions are looked up as data (island group, province-to-region map), so an enum would add nothing.

The seed generator validates every CSV value against these same C# definitions, so the seed, the code and the CHECKs can't drift apart (Appendix A).
