using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CloudAccounting.Modules.Users.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Seed_More_Users : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Injecting a raw PostgreSQL block using string interpolation or verbatim strings
        migrationBuilder.Sql(@"
            INSERT INTO ""users"".""user"" (""id"", ""email"", ""first_name"", ""last_name"", ""identity_id"", ""company_id"")
            VALUES
                ('4b4785e4-80f5-4fd0-8b41-412acfc81470', 'bthomas@cloudaccounting.com', 'Brian', 'Thomas', 'e4f19053-f358-493b-be9a-1b5ca722dd2a','e9c28d8f-37f7-4948-b21a-28eb954f3791'),
                ('0415a9ae-8bfe-442a-aff6-ab200b67f8e5', 'henry.quebec@cloudaccounting.com', 'Henry', 'Quebec', '8fdeba15-6445-4b96-9865-380d670fe3cf', 'e9c28d8f-37f7-4948-b21a-28eb954f3791'),
                ('dc123ae4-9a31-4662-bce9-b276487a01bd', 'shawn.rao@cloudaccounting.com', 'Shawn', 'Rao', '0848e07a-9f43-4e0a-8431-eb52698471f3', 'e9c28d8f-37f7-4948-b21a-28eb954f3791');
            ");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Rollback script to ensure clean migrations
        migrationBuilder.Sql(@"
                DELETE FROM ""users"".""user"" 
                WHERE ""id"" IN ('4b4785e4-80f5-4fd0-8b41-412acfc81470', '0415a9ae-8bfe-442a-aff6-ab200b67f8e5', 'dc123ae4-9a31-4662-bce9-b276487a01bd');
            ");
    }
}
