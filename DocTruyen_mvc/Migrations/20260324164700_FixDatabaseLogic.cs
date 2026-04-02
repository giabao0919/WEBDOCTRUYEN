using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocTruyen.Migrations
{
    /// <inheritdoc />
    public partial class FixDatabaseLogic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LichSuDoc_Truyen_TruyenId",
                table: "LichSuDoc");

            migrationBuilder.DropForeignKey(
                name: "FK_Truyen_TacGia_TacGiaId",
                table: "Truyen");

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuDoc_Truyen_TruyenId",
                table: "LichSuDoc",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Truyen_TacGia_TacGiaId",
                table: "Truyen",
                column: "TacGiaId",
                principalTable: "TacGia",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LichSuDoc_Truyen_TruyenId",
                table: "LichSuDoc");

            migrationBuilder.DropForeignKey(
                name: "FK_Truyen_TacGia_TacGiaId",
                table: "Truyen");

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuDoc_Truyen_TruyenId",
                table: "LichSuDoc",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Truyen_TacGia_TacGiaId",
                table: "Truyen",
                column: "TacGiaId",
                principalTable: "TacGia",
                principalColumn: "Id");
        }
    }
}
