# Plain SQL repositories over Microsoft.Data.SqlClient, no ORM

Data access is one repository class per table (NFR-10) in the `Data` folder. Each writes its own parameterized SQL with `SqlCommand` and maps rows by hand from `SqlDataReader` (NFR-02, NFR-04). No ORM or micro-mapper is used. Two reasons: the order transaction depends on one exact guarded statement (`UPDATE Products SET Stock = Stock - @qty WHERE ProductId = @id AND Stock >= @qty`, checking the rows affected), and the course grade benefits from showing ADO.NET directly. The cost is about 10–20 lines of mapping per table, which we accept.

A repository method that must join a transaction takes the open `SqlConnection` and `SqlTransaction` as parameters. The order transaction itself is coordinated outside the repositories, because it spans the Products, Orders, OrderItems, OrderStatusHistory and CartItems tables (SRS Section 5).

## Considered Options

- **Dapper.** It keeps hand-written SQL and `SqlTransaction` and removes the mapping boilerplate. We rejected it because panelists may read it as an ORM, and it adds a dependency to a project whose data-access code is part of what is graded.
- **EF Core.** Migrations and a model-first schema fight the one generated create-and-seed script (NFR-02). It also hides the guarded stock UPDATE and the CHECK constraints the SRS specifies.
