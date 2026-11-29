# Money is decimal, rounded half away from zero

All money is C# `decimal` and SQL `DECIMAL(10,2)`; `float` and `double` never hold money. The only rounding step is the Platform fee: `Math.Round(itemSubtotal * 0.05m, 2, MidpointRounding.AwayFromZero)` (SRS Section 5). This is deliberate because C#'s default `Math.Round` rounds halves to even (banker's rounding). That would make ₱10.10 × 5% = ₱0.505 come out as ₱0.50, while SQL `ROUND` gives ₱0.51.

The fee, shipping and totals are computed once in C# at Checkout and stored on the order. SQL never recomputes them. Item subtotals need no rounding, because they are two-decimal prices times whole quantities. Values derived for display only, such as the margin calculator's margin %, are rounded at display time and never stored.
