using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EmergencyRequests.Migrations;

/// <inheritdoc />
public partial class _20261216125449_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "sites",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sites", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                login = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                password = table.Column<string>(type: "text", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                surname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                patronymic = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                role = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "tickets",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                status = table.Column<string>(type: "text", nullable: false),
                site_id = table.Column<int>(type: "integer", nullable: false),
                created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                assignee_user_id = table.Column<int>(type: "integer", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tickets", x => x.id);
                table.ForeignKey(
                    name: "FK_tickets_sites_site_id",
                    column: x => x.site_id,
                    principalTable: "sites",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_tickets_users_assignee_user_id",
                    column: x => x.assignee_user_id,
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "FK_tickets_users_created_by_user_id",
                    column: x => x.created_by_user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_tickets_assignee_user_id",
            table: "tickets",
            column: "assignee_user_id");

        migrationBuilder.CreateIndex(
            name: "IX_tickets_created_by_user_id",
            table: "tickets",
            column: "created_by_user_id");

        migrationBuilder.CreateIndex(
            name: "IX_tickets_site_id",
            table: "tickets",
            column: "site_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "tickets");

        migrationBuilder.DropTable(
            name: "sites");

        migrationBuilder.DropTable(
            name: "users");
    }
}
