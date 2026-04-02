using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocTruyen.Migrations
{
    /// <inheritdoc />
    public partial class LocalizeDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Chap__id_truyen__5BE2A6F2",
                table: "Chap");

            migrationBuilder.DropForeignKey(
                name: "FK__Truyen__id_tacgi__5CD6CB2B",
                table: "Truyen");

            migrationBuilder.DropForeignKey(
                name: "FK__Truyen_Lo__id_lo__5DCAEF64",
                table: "Truyen_Loai");

            migrationBuilder.DropForeignKey(
                name: "FK__Truyen_Lo__id_tr__5EBF139D",
                table: "Truyen_Loai");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Truyen",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_Users",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_Ratings_Truyen",
                table: "Ratings");

            migrationBuilder.DropForeignKey(
                name: "FK_Wallets_Users",
                table: "Wallets");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_Users",
                table: "PurchasedChapters");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_Chap",
                table: "PurchasedChapters");

            migrationBuilder.DropForeignKey(
                name: "FK_Noti_Users",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Truyen_NhomDich",
                table: "Truyen");

            migrationBuilder.Sql("ALTER TABLE Ratings DROP CONSTRAINT CK__Ratings__Star__74AE54BC");
            migrationBuilder.DropPrimaryKey(
                name: "PK__Users__3214EC072324723E",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Truyen_L__D04F4E54BDE7DAE8",
                table: "Truyen_Loai");

            migrationBuilder.DropPrimaryKey(
                name: "PK__ReadingH__3214EC07CB960BDB",
                table: "ReadingHistories");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Loai__3213E83F0B42FB6A",
                table: "Loai");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Favorite__3214EC07B215F694",
                table: "Favorites");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Chap__3213E83FA6D22CB1",
                table: "Chap");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Truyen__3213E83F66E31C66",
                table: "Truyen");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Comments__3214EC07D87379A0",
                table: "Comments");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Ratings__3214EC0730C70D44",
                table: "Ratings");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Wallets__1788CC4CBEDCEDEB",
                table: "Wallets");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Transact__3214EC07612D0530",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Purchase__FB8EB72C013AFD77",
                table: "PurchasedChapters");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Notifica__3214EC076C2A3F3D",
                table: "Notifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK__TacGia__3213E83F84FD59F4",
                table: "TacGia");

            migrationBuilder.DropPrimaryKey(
                name: "PK__NhomDich__3213E83FB7CFE750",
                table: "NhomDich");

            migrationBuilder.DropColumn(
                name: "so_chap",
                table: "Chap");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "NguoiDung");

            migrationBuilder.RenameTable(
                name: "Truyen_Loai",
                newName: "Truyen_TheLoai");

            migrationBuilder.RenameTable(
                name: "ReadingHistories",
                newName: "LichSuDoc");

            migrationBuilder.RenameTable(
                name: "Loai",
                newName: "TheLoai");

            migrationBuilder.RenameTable(
                name: "Favorites",
                newName: "TheoDoi");

            migrationBuilder.RenameTable(
                name: "Chap",
                newName: "Chuong");

            migrationBuilder.RenameColumn(
                name: "ten",
                table: "Truyen",
                newName: "Ten");

            migrationBuilder.RenameColumn(
                name: "mota",
                table: "Truyen",
                newName: "MoTa");

            migrationBuilder.RenameColumn(
                name: "anh",
                table: "Truyen",
                newName: "Anh");

            migrationBuilder.RenameColumn(
                name: "id_tacgia",
                table: "Truyen",
                newName: "TacGiaId");

            migrationBuilder.RenameColumn(
                name: "view_count",
                table: "Truyen",
                newName: "LuotXem");

            migrationBuilder.RenameColumn(
                name: "trang_thai",
                table: "Truyen",
                newName: "TrangThai");


            migrationBuilder.RenameColumn(
                name: "tieusu",
                table: "TacGia",
                newName: "TieuSu");

            migrationBuilder.RenameColumn(
                name: "ten",
                table: "TacGia",
                newName: "Ten");

            migrationBuilder.RenameColumn(
                name: "anh_daidien",
                table: "TacGia",
                newName: "AnhDaiDien");

            migrationBuilder.RenameColumn(
                name: "pass",
                table: "NguoiDung",
                newName: "TaiKhoan");

            migrationBuilder.RenameColumn(
                name: "acc",
                table: "NguoiDung",
                newName: "MatKhau");

            migrationBuilder.RenameColumn(
                name: "Level",
                table: "NguoiDung",
                newName: "CapDo");

            migrationBuilder.RenameColumn(
                name: "id_loai",
                table: "Truyen_TheLoai",
                newName: "LoaiId");

            migrationBuilder.RenameColumn(
                name: "id_truyen",
                table: "Truyen_TheLoai",
                newName: "TruyenId");


            migrationBuilder.RenameColumn(
                name: "LastReadAt",
                table: "LichSuDoc",
                newName: "DocLanCuoi");


            migrationBuilder.RenameColumn(
                name: "ten",
                table: "TheLoai",
                newName: "Ten");

            migrationBuilder.RenameColumn(
                name: "AddedAt",
                table: "TheoDoi",
                newName: "ThemLuc");


            migrationBuilder.RenameColumn(
                name: "tieude",
                table: "Chuong",
                newName: "TieuDe");

            migrationBuilder.RenameColumn(
                name: "Noidung",
                table: "Chuong",
                newName: "NoiDung");

            migrationBuilder.RenameColumn(
                name: "id_truyen",
                table: "Chuong",
                newName: "TruyenId");

            migrationBuilder.RenameColumn(
                name: "ngay_dang",
                table: "Chuong",
                newName: "NgayDang");


            migrationBuilder.RenameColumn(
                name: "id_nhomdich",
                table: "Truyen",
                newName: "NhomDichId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Truyen",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Chuong",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "TheLoai",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "TacGia",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "NhomDich",
                newName: "Id");

            migrationBuilder.RenameTable(name: "Comments", newName: "BinhLuan");
            migrationBuilder.RenameColumn(name: "Content", table: "BinhLuan", newName: "NoiDung");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "BinhLuan", newName: "TaoLuc");
            migrationBuilder.RenameColumn(name: "ParentCommentId", table: "BinhLuan", newName: "BinhLuanChaId");

            migrationBuilder.RenameTable(name: "Ratings", newName: "DanhGia");
            migrationBuilder.RenameColumn(name: "Star", table: "DanhGia", newName: "SaoSo");
            migrationBuilder.RenameColumn(name: "ReviewText", table: "DanhGia", newName: "NhanXet");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "DanhGia", newName: "TaoLuc");

            migrationBuilder.RenameTable(name: "Wallets", newName: "ViTien");
            migrationBuilder.RenameColumn(name: "Balance", table: "ViTien", newName: "SoDu");
            migrationBuilder.RenameColumn(name: "UpdatedAt", table: "ViTien", newName: "CapNhatLuc");

            migrationBuilder.RenameTable(name: "Transactions", newName: "GiaoDich");
            migrationBuilder.RenameColumn(name: "Amount", table: "GiaoDich", newName: "SoTien");
            migrationBuilder.RenameColumn(name: "Type", table: "GiaoDich", newName: "LoaiGD");
            migrationBuilder.RenameColumn(name: "Status", table: "GiaoDich", newName: "TrangThai");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "GiaoDich", newName: "TaoLuc");

            migrationBuilder.RenameTable(name: "PurchasedChapters", newName: "ChuongDaMua");
            migrationBuilder.RenameColumn(name: "Price", table: "ChuongDaMua", newName: "GiaMua");
            migrationBuilder.RenameColumn(name: "PurchasedAt", table: "ChuongDaMua", newName: "MuaLuc");

            migrationBuilder.RenameTable(name: "Notifications", newName: "ThongBao");
            migrationBuilder.RenameColumn(name: "Title", table: "ThongBao", newName: "TieuDe");
            migrationBuilder.RenameColumn(name: "Message", table: "ThongBao", newName: "NoiDung");
            migrationBuilder.RenameColumn(name: "IsRead", table: "ThongBao", newName: "DaDoc");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "ThongBao", newName: "TaoLuc");
            migrationBuilder.RenameColumn(name: "Link", table: "ThongBao", newName: "LienKet");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NguoiDung",
                table: "NguoiDung",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Truyen_TheLoai",
                table: "Truyen_TheLoai",
                columns: new[] { "TruyenId", "LoaiId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_LichSuDoc",
                table: "LichSuDoc",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TheLoai",
                table: "TheLoai",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TheoDoi",
                table: "TheoDoi",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Chuong",
                table: "Chuong",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BinhLuan",
                table: "BinhLuan",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChuongDaMua",
                table: "ChuongDaMua",
                columns: new[] { "UserId", "ChapId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_DanhGia",
                table: "DanhGia",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GiaoDich",
                table: "GiaoDich",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Truyen",
                table: "Truyen",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ThongBao",
                table: "ThongBao",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ViTien",
                table: "ViTien",
                column: "UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TacGia",
                table: "TacGia",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NhomDich",
                table: "NhomDich",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Truyen_NhomDichId",
                table: "Truyen",
                column: "NhomDichId");

            migrationBuilder.CreateIndex(
                name: "IX_BinhLuan_BinhLuanChaId",
                table: "BinhLuan",
                column: "BinhLuanChaId");

            migrationBuilder.CreateIndex(
                name: "IX_BinhLuan_ChapId",
                table: "BinhLuan",
                column: "ChapId");

            migrationBuilder.CreateIndex(
                name: "IX_BinhLuan_TruyenId",
                table: "BinhLuan",
                column: "TruyenId");

            migrationBuilder.CreateIndex(
                name: "IX_BinhLuan_UserId",
                table: "BinhLuan",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChuongDaMua_ChapId",
                table: "ChuongDaMua",
                column: "ChapId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGia_TruyenId",
                table: "DanhGia",
                column: "TruyenId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGia_UserId",
                table: "DanhGia",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoDich_UserId",
                table: "GiaoDich",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ThongBao_UserId",
                table: "ThongBao",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Chuong_Truyen_TruyenId",
                table: "Chuong",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuDoc_Chuong_ChapId",
                table: "LichSuDoc",
                column: "ChapId",
                principalTable: "Chuong",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuDoc_NguoiDung_UserId",
                table: "LichSuDoc",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuDoc_Truyen_TruyenId",
                table: "LichSuDoc",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_TheoDoi_NguoiDung_UserId",
                table: "TheoDoi",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TheoDoi_Truyen_TruyenId",
                table: "TheoDoi",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Truyen_NhomDich_NhomDichId",
                table: "Truyen",
                column: "NhomDichId",
                principalTable: "NhomDich",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Truyen_TacGia_TacGiaId",
                table: "Truyen",
                column: "TacGiaId",
                principalTable: "TacGia",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Truyen_TheLoai_TheLoai_LoaiId",
                table: "Truyen_TheLoai",
                column: "LoaiId",
                principalTable: "TheLoai",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Truyen_TheLoai_Truyen_TruyenId",
                table: "Truyen_TheLoai",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BinhLuan_BinhLuanChaId",
                table: "BinhLuan",
                column: "BinhLuanChaId",
                principalTable: "BinhLuan",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BinhLuan_Chuong_ChapId",
                table: "BinhLuan",
                column: "ChapId",
                principalTable: "Chuong",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BinhLuan_NguoiDung_UserId",
                table: "BinhLuan",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BinhLuan_Truyen_TruyenId",
                table: "BinhLuan",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_ChuongDaMua_Chuong_ChapId",
                table: "ChuongDaMua",
                column: "ChapId",
                principalTable: "Chuong",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChuongDaMua_NguoiDung_UserId",
                table: "ChuongDaMua",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGia_NguoiDung_UserId",
                table: "DanhGia",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGia_Truyen_TruyenId",
                table: "DanhGia",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoDich_NguoiDung_UserId",
                table: "GiaoDich",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ThongBao_NguoiDung_UserId",
                table: "ThongBao",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ViTien_NguoiDung_UserId",
                table: "ViTien",
                column: "UserId",
                principalTable: "NguoiDung",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.Sql("ALTER TABLE DanhGia ADD CONSTRAINT CK_DanhGia_SaoSo CHECK (SaoSo >= 1 AND SaoSo <= 5)");        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Chuong_Truyen_TruyenId",
                table: "Chuong");

            migrationBuilder.DropForeignKey(
                name: "FK_LichSuDoc_Chuong_ChapId",
                table: "LichSuDoc");

            migrationBuilder.DropForeignKey(
                name: "FK_LichSuDoc_NguoiDung_UserId",
                table: "LichSuDoc");

            migrationBuilder.DropForeignKey(
                name: "FK_LichSuDoc_Truyen_TruyenId",
                table: "LichSuDoc");

            migrationBuilder.DropForeignKey(
                name: "FK_TheoDoi_NguoiDung_UserId",
                table: "TheoDoi");

            migrationBuilder.DropForeignKey(
                name: "FK_TheoDoi_Truyen_TruyenId",
                table: "TheoDoi");

            migrationBuilder.DropForeignKey(
                name: "FK_Truyen_NhomDich_NhomDichId",
                table: "Truyen");

            migrationBuilder.DropForeignKey(
                name: "FK_Truyen_TacGia_TacGiaId",
                table: "Truyen");

            migrationBuilder.DropForeignKey(
                name: "FK_Truyen_TheLoai_TheLoai_LoaiId",
                table: "Truyen_TheLoai");

            migrationBuilder.DropForeignKey(
                name: "FK_Truyen_TheLoai_Truyen_TruyenId",
                table: "Truyen_TheLoai");

            migrationBuilder.DropForeignKey(
                name: "FK_BinhLuan_BinhLuanChaId",
                table: "BinhLuan");

            migrationBuilder.DropForeignKey(
                name: "FK_BinhLuan_Chuong_ChapId",
                table: "BinhLuan");

            migrationBuilder.DropForeignKey(
                name: "FK_BinhLuan_NguoiDung_UserId",
                table: "BinhLuan");

            migrationBuilder.DropForeignKey(
                name: "FK_BinhLuan_Truyen_TruyenId",
                table: "BinhLuan");

            migrationBuilder.DropForeignKey(
                name: "FK_ChuongDaMua_Chuong_ChapId",
                table: "ChuongDaMua");

            migrationBuilder.DropForeignKey(
                name: "FK_ChuongDaMua_NguoiDung_UserId",
                table: "ChuongDaMua");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGia_NguoiDung_UserId",
                table: "DanhGia");

            migrationBuilder.DropForeignKey(
                name: "FK_DanhGia_Truyen_TruyenId",
                table: "DanhGia");

            migrationBuilder.DropForeignKey(
                name: "FK_GiaoDich_NguoiDung_UserId",
                table: "GiaoDich");

            migrationBuilder.DropForeignKey(
                name: "FK_ThongBao_NguoiDung_UserId",
                table: "ThongBao");

            migrationBuilder.DropForeignKey(
                name: "FK_ViTien_NguoiDung_UserId",
                table: "ViTien");

            migrationBuilder.Sql("ALTER TABLE DanhGia DROP CONSTRAINT CK_DanhGia_SaoSo");            migrationBuilder.RenameTable(name: "BinhLuan", newName: "Comments");
            migrationBuilder.RenameColumn(name: "NoiDung", table: "Comments", newName: "Content");
            migrationBuilder.RenameColumn(name: "TaoLuc", table: "Comments", newName: "CreatedAt");
            migrationBuilder.RenameColumn(name: "BinhLuanChaId", table: "Comments", newName: "ParentCommentId");

            migrationBuilder.RenameTable(name: "DanhGia", newName: "Ratings");
            migrationBuilder.RenameColumn(name: "SaoSo", table: "Ratings", newName: "Star");
            migrationBuilder.RenameColumn(name: "NhanXet", table: "Ratings", newName: "ReviewText");
            migrationBuilder.RenameColumn(name: "TaoLuc", table: "Ratings", newName: "CreatedAt");

            migrationBuilder.RenameTable(name: "ViTien", newName: "Wallets");
            migrationBuilder.RenameColumn(name: "SoDu", table: "Wallets", newName: "Balance");
            migrationBuilder.RenameColumn(name: "CapNhatLuc", table: "Wallets", newName: "UpdatedAt");

            migrationBuilder.RenameTable(name: "GiaoDich", newName: "Transactions");
            migrationBuilder.RenameColumn(name: "SoTien", table: "Transactions", newName: "Amount");
            migrationBuilder.RenameColumn(name: "LoaiGD", table: "Transactions", newName: "Type");
            migrationBuilder.RenameColumn(name: "TrangThai", table: "Transactions", newName: "Status");
            migrationBuilder.RenameColumn(name: "TaoLuc", table: "Transactions", newName: "CreatedAt");

            migrationBuilder.RenameTable(name: "ChuongDaMua", newName: "PurchasedChapters");
            migrationBuilder.RenameColumn(name: "GiaMua", table: "PurchasedChapters", newName: "Price");
            migrationBuilder.RenameColumn(name: "MuaLuc", table: "PurchasedChapters", newName: "PurchasedAt");

            migrationBuilder.RenameTable(name: "ThongBao", newName: "Notifications");
            migrationBuilder.RenameColumn(name: "TieuDe", table: "Notifications", newName: "Title");
            migrationBuilder.RenameColumn(name: "NoiDung", table: "Notifications", newName: "Message");
            migrationBuilder.RenameColumn(name: "DaDoc", table: "Notifications", newName: "IsRead");
            migrationBuilder.RenameColumn(name: "TaoLuc", table: "Notifications", newName: "CreatedAt");
            migrationBuilder.RenameColumn(name: "LienKet", table: "Notifications", newName: "Link");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Truyen_TheLoai",
                table: "Truyen_TheLoai");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TheoDoi",
                table: "TheoDoi");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TheLoai",
                table: "TheLoai");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NguoiDung",
                table: "NguoiDung");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LichSuDoc",
                table: "LichSuDoc");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Chuong",
                table: "Chuong");

            migrationBuilder.RenameColumn(
                name: "NhomDichId",
                table: "Truyen",
                newName: "id_nhomdich");

            migrationBuilder.RenameTable(
                name: "Truyen_TheLoai",
                newName: "Truyen_Loai");

            migrationBuilder.RenameTable(
                name: "TheoDoi",
                newName: "Favorites");

            migrationBuilder.RenameTable(
                name: "TheLoai",
                newName: "Loai");

            migrationBuilder.RenameTable(
                name: "NguoiDung",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "LichSuDoc",
                newName: "ReadingHistories");

            migrationBuilder.RenameTable(
                name: "Chuong",
                newName: "Chap");

            migrationBuilder.RenameColumn(
                name: "Ten",
                table: "Truyen",
                newName: "ten");

            migrationBuilder.RenameColumn(
                name: "MoTa",
                table: "Truyen",
                newName: "mota");

            migrationBuilder.RenameColumn(
                name: "Anh",
                table: "Truyen",
                newName: "anh");

            migrationBuilder.RenameColumn(
                name: "TacGiaId",
                table: "Truyen",
                newName: "id_tacgia");

            migrationBuilder.RenameColumn(
                name: "TrangThai",
                table: "Truyen",
                newName: "trang_thai");

            migrationBuilder.RenameColumn(
                name: "LuotXem",
                table: "Truyen",
                newName: "view_count");

            migrationBuilder.RenameColumn(
                name: "TieuSu",
                table: "TacGia",
                newName: "tieusu");

            migrationBuilder.RenameColumn(
                name: "Ten",
                table: "TacGia",
                newName: "ten");

            migrationBuilder.RenameColumn(
                name: "AnhDaiDien",
                table: "TacGia",
                newName: "anh_daidien");

            migrationBuilder.RenameColumn(
                name: "LoaiId",
                table: "Truyen_Loai",
                newName: "id_loai");

            migrationBuilder.RenameColumn(
                name: "TruyenId",
                table: "Truyen_Loai",
                newName: "id_truyen");

            migrationBuilder.RenameColumn(
                name: "ThemLuc",
                table: "Favorites",
                newName: "AddedAt");

            migrationBuilder.RenameColumn(
                name: "Ten",
                table: "Loai",
                newName: "ten");

            migrationBuilder.RenameColumn(
                name: "TaiKhoan",
                table: "Users",
                newName: "pass");

            migrationBuilder.RenameColumn(
                name: "MatKhau",
                table: "Users",
                newName: "acc");

            migrationBuilder.RenameColumn(
                name: "CapDo",
                table: "Users",
                newName: "Level");

            migrationBuilder.RenameColumn(
                name: "DocLanCuoi",
                table: "ReadingHistories",
                newName: "LastReadAt");

            migrationBuilder.RenameColumn(
                name: "TieuDe",
                table: "Chap",
                newName: "tieude");

            migrationBuilder.RenameColumn(
                name: "NoiDung",
                table: "Chap",
                newName: "Noidung");

            migrationBuilder.RenameColumn(
                name: "TruyenId",
                table: "Chap",
                newName: "id_truyen");

            migrationBuilder.RenameColumn(
                name: "NgayDang",
                table: "Chap",
                newName: "ngay_dang");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Truyen_L__D04F4E54BDE7DAE8",
                table: "Truyen_Loai",
                columns: new[] { "id_truyen", "id_loai" });

            migrationBuilder.AddPrimaryKey(
                name: "PK__Favorite__3214EC07B215F694",
                table: "Favorites",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Loai__3213E83F0B42FB6A",
                table: "Loai",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Users__3214EC072324723E",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__ReadingH__3214EC07CB960BDB",
                table: "ReadingHistories",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Chap__3213E83FA6D22CB1",
                table: "Chap",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK__Chap__id_truyen__5BE2A6F2",
                table: "Chap",
                column: "id_truyen",
                principalTable: "Truyen",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Truyen__id_tacgi__5CD6CB2B",
                table: "Truyen",
                column: "id_tacgia",
                principalTable: "TacGia",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK__Truyen_Lo__id_lo__5DCAEF64",
                table: "Truyen_Loai",
                column: "id_loai",
                principalTable: "Loai",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Truyen_Lo__id_tr__5EBF139D",
                table: "Truyen_Loai",
                column: "id_truyen",
                principalTable: "Truyen",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users",
                table: "Comments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Truyen",
                table: "Comments",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_Users",
                table: "Ratings",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ratings_Truyen",
                table: "Ratings",
                column: "TruyenId",
                principalTable: "Truyen",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Wallets_Users",
                table: "Wallets",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchase_Users",
                table: "PurchasedChapters",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchase_Chap",
                table: "PurchasedChapters",
                column: "ChapId",
                principalTable: "Chap",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Noti_Users",
                table: "Notifications",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Truyen_NhomDich",
                table: "Truyen",
                column: "id_nhomdich",
                principalTable: "NhomDich",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.Sql("ALTER TABLE Ratings ADD CONSTRAINT CK__Ratings__Star__74AE54BC CHECK (Star >= 1 AND Star <= 5)");        }
    }
}
