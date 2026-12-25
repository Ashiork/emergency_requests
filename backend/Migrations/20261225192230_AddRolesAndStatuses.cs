using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EmergencyRequests.Migrations;

/// <inheritdoc />
public partial class _20261225192230_AddRolesAndStatuses : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "role",
            table: "users");

        migrationBuilder.DropColumn(
            name: "status",
            table: "tickets");

        migrationBuilder.AlterColumn<string>(
            name: "password",
            table: "users",
            type: "character varying(255)",
            maxLength: 255,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AddColumn<int>(
            name: "role_id",
            table: "users",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "status_id",
            table: "tickets",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "roles",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_roles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "statuses",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_statuses", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_users_role_id",
            table: "users",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "IX_tickets_status_id",
            table: "tickets",
            column: "status_id");

        migrationBuilder.AddForeignKey(
            name: "FK_tickets_statuses_status_id",
            table: "tickets",
            column: "status_id",
            principalTable: "statuses",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_users_roles_role_id",
            table: "users",
            column: "role_id",
            principalTable: "roles",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_tickets_statuses_status_id",
            table: "tickets");

        migrationBuilder.DropForeignKey(
            name: "FK_users_roles_role_id",
            table: "users");

        migrationBuilder.DropTable(
            name: "roles");

        migrationBuilder.DropTable(
            name: "statuses");

        migrationBuilder.DropIndex(
            name: "IX_users_role_id",
            table: "users");

        migrationBuilder.DropIndex(
            name: "IX_tickets_status_id",
            table: "tickets");

        migrationBuilder.DropColumn(
            name: "role_id",
            table: "users");

        migrationBuilder.DropColumn(
            name: "status_id",
            table: "tickets");

        migrationBuilder.AlterColumn<string>(
            name: "password",
            table: "users",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(255)",
            oldMaxLength: 255);

        migrationBuilder.AddColumn<string>(
            name: "role",
            table: "users",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "status",
            table: "tickets",
            type: "text",
            nullable: false,
            defaultValue: "");
    }
}
