using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaaS3.Workflows.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WorkflowSla : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SlaExpectedMinutes",
                table: "Workflows",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SlaWarningMinutes",
                table: "Workflows",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DurationSeconds",
                table: "WorkflowExecutions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlaStatus",
                table: "WorkflowExecutions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SlaExpectedMinutes",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "SlaWarningMinutes",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "DurationSeconds",
                table: "WorkflowExecutions");

            migrationBuilder.DropColumn(
                name: "SlaStatus",
                table: "WorkflowExecutions");
        }
    }
}
