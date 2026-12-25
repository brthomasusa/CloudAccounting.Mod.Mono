using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CloudAccounting.Modules.Users.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Seed_More_Users2Roles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Injecting a raw PostgreSQL block using string interpolation or verbatim strings
        migrationBuilder.Sql(@"
            INSERT INTO ""users"".""user_roles"" (""role_name"", ""user_id"")
            VALUES
                ('TenantAdmin', '4b4785e4-80f5-4fd0-8b41-412acfc81470'),
                ('TenantAdmin', '0415a9ae-8bfe-442a-aff6-ab200b67f8e5'),
                ('TenantAdmin', 'dc123ae4-9a31-4662-bce9-b276487a01bd');
            ");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Rollback script to ensure clean migrations
        migrationBuilder.Sql(@"
                DELETE FROM ""users"".""user_roles"" 
                WHERE ""user_id"" IN ('4b4785e4-80f5-4fd0-8b41-412acfc81470', '0415a9ae-8bfe-442a-aff6-ab200b67f8e5', 'dc123ae4-9a31-4662-bce9-b276487a01bd');
            ");
    }
}
