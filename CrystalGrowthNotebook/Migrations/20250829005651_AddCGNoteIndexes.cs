using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrystalGrowthNotebook.Migrations
{
    /// <inheritdoc />
    public partial class AddCGNoteIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CGNotes_MachineName_CrystalGrowthDate",
                table: "CGNotes",
                columns: new[] { "MachineName", "CrystalGrowthDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CGNotes_MachineName_CrystalGrowthDate",
                table: "CGNotes");
        }
    }
}
