using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocTruyen.Migrations
{
    /// <inheritdoc />
    public partial class AddAuth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "noidung",
                table: "Chap",
                newName: "Noidung");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Noidung",
                table: "Chap",
                newName: "noidung");
        }
    }
}
