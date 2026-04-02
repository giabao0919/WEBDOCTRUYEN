using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocTruyen.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Loai",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ten = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loai", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TacGia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ten = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tieusu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    anh_daidien = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TacGia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    acc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Truyen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ten = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    id_tacgia = table.Column<int>(type: "int", nullable: true),
                    anh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mota = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    view_count = table.Column<int>(type: "int", nullable: false),
                    trang_thai = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Truyen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Truyen_TacGia_id_tacgia",
                        column: x => x.id_tacgia,
                        principalTable: "TacGia",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Chap",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_truyen = table.Column<int>(type: "int", nullable: false),
                    so_chap = table.Column<float>(type: "real", nullable: false),
                    tieude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    noidung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ngay_dang = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chap_Truyen_id_truyen",
                        column: x => x.id_truyen,
                        principalTable: "Truyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TruyenId = table.Column<int>(type: "int", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_Truyen_TruyenId",
                        column: x => x.TruyenId,
                        principalTable: "Truyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Truyen_Loai",
                columns: table => new
                {
                    id_truyen = table.Column<int>(type: "int", nullable: false),
                    id_loai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Truyen_Loai", x => new { x.id_truyen, x.id_loai });
                    table.ForeignKey(
                        name: "FK_Truyen_Loai_Loai_id_loai",
                        column: x => x.id_loai,
                        principalTable: "Loai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Truyen_Loai_Truyen_id_truyen",
                        column: x => x.id_truyen,
                        principalTable: "Truyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReadingHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TruyenId = table.Column<int>(type: "int", nullable: false),
                    ChapId = table.Column<int>(type: "int", nullable: false),
                    LastReadAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReadingHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReadingHistories_Chap_ChapId",
                        column: x => x.ChapId,
                        principalTable: "Chap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReadingHistories_Truyen_TruyenId",
                        column: x => x.TruyenId,
                        principalTable: "Truyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReadingHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Chap_id_truyen",
                table: "Chap",
                column: "id_truyen");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_TruyenId",
                table: "Favorites",
                column: "TruyenId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId",
                table: "Favorites",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingHistories_ChapId",
                table: "ReadingHistories",
                column: "ChapId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingHistories_TruyenId",
                table: "ReadingHistories",
                column: "TruyenId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingHistories_UserId",
                table: "ReadingHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Truyen_id_tacgia",
                table: "Truyen",
                column: "id_tacgia");

            migrationBuilder.CreateIndex(
                name: "IX_Truyen_Loai_id_loai",
                table: "Truyen_Loai",
                column: "id_loai");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "ReadingHistories");

            migrationBuilder.DropTable(
                name: "Truyen_Loai");

            migrationBuilder.DropTable(
                name: "Chap");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Loai");

            migrationBuilder.DropTable(
                name: "Truyen");

            migrationBuilder.DropTable(
                name: "TacGia");
        }
    }
}
