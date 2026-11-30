using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthWay.Agents.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddComplaintSeverity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "severity",
                table: "complaint",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "unknown");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "severity",
                table: "complaint");
        }
    }
}
