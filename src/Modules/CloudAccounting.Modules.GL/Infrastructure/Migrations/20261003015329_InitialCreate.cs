using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CloudAccounting.Modules.GL.Infrastructure.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    private static readonly string[] columns = new[] { "id", "address_line1", "address_line2", "city", "contact_email", "contact_fax", "contact_first_name", "contact_last_name", "contact_middle_name", "contact_telephone", "created_on", "modified_on", "name", "state_code", "zipcode" };
    private static readonly string[] columnsArray = new[] { "id", "address_line1", "address_line2", "city", "company_name", "created_on", "domain_name", "fax", "modified_on", "phone", "state_code", "tenant_id", "zipcode" };



    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "gl");

        migrationBuilder.CreateTable(
            name: "inbox_message_consumers",
            schema: "gl",
            columns: table => new
            {
                inbox_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_inbox_message_consumers", x => new { x.inbox_message_id, x.name });
            });

        migrationBuilder.CreateTable(
            name: "inbox_messages",
            schema: "gl",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "text", nullable: true),
                content = table.Column<string>(type: "jsonb", maxLength: 2000, nullable: true),
                occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_inbox_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "outbox_message_consumers",
            schema: "gl",
            columns: table => new
            {
                outbox_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_outbox_message_consumers", x => new { x.outbox_message_id, x.name });
            });

        migrationBuilder.CreateTable(
            name: "outbox_messages",
            schema: "gl",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "text", nullable: true),
                content = table.Column<string>(type: "jsonb", maxLength: 2000, nullable: true),
                occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_outbox_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "tenants",
            schema: "gl",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                contact_first_name = table.Column<string>(type: "text", nullable: false),
                contact_middle_name = table.Column<string>(type: "text", nullable: true),
                contact_last_name = table.Column<string>(type: "text", nullable: false),
                contact_telephone = table.Column<string>(type: "text", nullable: false),
                contact_fax = table.Column<string>(type: "text", nullable: true),
                contact_email = table.Column<string>(type: "text", nullable: true),
                address_line1 = table.Column<string>(type: "text", nullable: false),
                address_line2 = table.Column<string>(type: "text", nullable: true),
                city = table.Column<string>(type: "text", nullable: false),
                state_code = table.Column<string>(type: "text", nullable: false),
                zipcode = table.Column<string>(type: "text", nullable: false),
                created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                modified_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("GL_TENANT_PKY", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "company",
            schema: "gl",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                company_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                address_line1 = table.Column<string>(type: "text", nullable: true),
                address_line2 = table.Column<string>(type: "text", nullable: true),
                city = table.Column<string>(type: "text", nullable: true),
                state_code = table.Column<string>(type: "text", nullable: true),
                zipcode = table.Column<string>(type: "text", nullable: true),
                phone = table.Column<string>(type: "text", nullable: true),
                fax = table.Column<string>(type: "text", nullable: true),
                domain_name = table.Column<string>(type: "text", nullable: true),
                created_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                modified_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_company", x => x.id);
                table.ForeignKey(
                    name: "fk_company_tenants_tenant_id",
                    column: x => x.tenant_id,
                    principalSchema: "gl",
                    principalTable: "tenants",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            schema: "gl",
            table: "tenants",
            columns: columns,
            values: new object[,]
            {
                { new Guid("8b389dd6-63cc-439a-926c-d328d42519de"), "5204 Reiger Ave", "1", "Dallas", "shawn.rao@raocapital.com", "214-555-1234", "Shawn", "Rao", "J", "214-555-5555", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "RAO Capital Fund, LLC", "TX", "75214" },
                { new Guid("e9c28d8f-37f7-4948-b21a-28eb954f3791"), "10740 N. Central Expressway", "Suite 300", "Dallas", "admin@cloudaccounting.com", "972-555-1234", "Brian", "Thomas", "Z", "972-555-5555", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "Cloud Accounting, LLC", "TX", "75231" },
                { new Guid("f9442f1b-806a-4a53-bfd9-930113aaf191"), "1455 Munger Ave", "", "Dallas", "h.quebec@henryqassociates.com", "214-555-1234", "Henry", "Quebec", "J", "214-555-5555", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "Henry Q & Associates", "TX", "75214" }
            });

        migrationBuilder.InsertData(
            schema: "gl",
            table: "company",
            columns: columnsArray,
            values: new object[,]
            {
                { new Guid("a8554d16-4bd5-4123-8a7f-2faae06a5e22"), "123 Ross Avenue", "Suite 1000", "Dallas", "Adventure works Cycles", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "adventureworkscycles.com", "972-555-1234", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "972-555-5555", "TX", new Guid("f9442f1b-806a-4a53-bfd9-930113aaf191"), "75214" },
                { new Guid("d6ae6f4a-4382-4843-8ed9-9ef053b86c4e"), "123 Capitol Street", "Suite 13", "Dallas", "Wide World Importers", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "WideWorldImporters.com", "972-555-1234", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "972-555-5555", "TX", new Guid("f9442f1b-806a-4a53-bfd9-930113aaf191"), "75214" },
                { new Guid("e9c28d8f-37f7-4948-b21a-28eb954f3791"), "10740 N. Central Expressway", "Suite 300", "Dallas", "Cloud Accounting, LLC", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "cloudaccounting.com", "972-555-1234", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "972-555-5555", "TX", new Guid("e9c28d8f-37f7-4948-b21a-28eb954f3791"), "75231" },
                { new Guid("edef5e9a-f26e-428e-b20f-66c1b1775322"), "789 Logistics Way", "Building B", "Dallas", "Big Dog Delivery", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "bigdogdelivery.com", "972-555-8888", new DateTime(2026, 9, 27, 19, 45, 0, 0, DateTimeKind.Utc), "972-555-9999", "TX", new Guid("8b389dd6-63cc-439a-926c-d328d42519de"), "75201" }
            });

        migrationBuilder.CreateIndex(
            name: "ix_company_company_name",
            schema: "gl",
            table: "company",
            column: "company_name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_company_tenant_id",
            schema: "gl",
            table: "company",
            column: "tenant_id");

        migrationBuilder.CreateIndex(
            name: "ix_tenants_name",
            schema: "gl",
            table: "tenants",
            column: "name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "company",
            schema: "gl");

        migrationBuilder.DropTable(
            name: "inbox_message_consumers",
            schema: "gl");

        migrationBuilder.DropTable(
            name: "inbox_messages",
            schema: "gl");

        migrationBuilder.DropTable(
            name: "outbox_message_consumers",
            schema: "gl");

        migrationBuilder.DropTable(
            name: "outbox_messages",
            schema: "gl");

        migrationBuilder.DropTable(
            name: "tenants",
            schema: "gl");
    }
}
