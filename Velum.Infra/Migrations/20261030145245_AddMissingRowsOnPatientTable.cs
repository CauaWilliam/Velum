using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velum.Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingRowsOnPatientTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Patients",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "Patients");
        }
    }
}
