using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CloudAccounting.Modules.Users.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Seed_User_Roles2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Injecting a raw PostgreSQL block using string interpolation or verbatim strings
        migrationBuilder.Sql(@"
            INSERT INTO ""users"".""user_roles"" (""role_name"", ""user_id"")
            VALUES
                ('SystemAdmin', 'a299f42e-3c9d-4d37-8ea8-a6735b68fe89'),
                ('TenantAdmin', 'a299f42e-3c9d-4d37-8ea8-a6735b68fe89');
            ");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Rollback script to ensure clean migrations
        migrationBuilder.Sql(@"
                DELETE FROM ""users"".""user_roles"" 
                WHERE ""role_name"" IN ('SystemAdmin', 'TenantAdmin');
            ");
    }
}
