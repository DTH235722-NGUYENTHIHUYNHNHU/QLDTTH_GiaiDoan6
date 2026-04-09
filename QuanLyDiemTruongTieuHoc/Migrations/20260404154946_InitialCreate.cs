using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTruongTieuHoc.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Khois",
                columns: table => new
                {
                    MaKhoi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhoi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Khois", x => x.MaKhoi);
                });

            migrationBuilder.CreateTable(
                name: "NamHocs",
                columns: table => new
                {
                    MaNamHoc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNamHoc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsHienTai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NamHocs", x => x.MaNamHoc);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDungs",
                columns: table => new
                {
                    MaND = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungs", x => x.MaND);
                });

            migrationBuilder.CreateTable(
                name: "MonHocs",
                columns: table => new
                {
                    MaMon = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenMon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaKhoi = table.Column<int>(type: "int", nullable: false),
                    LoaiMon = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonHocs", x => x.MaMon);
                    table.ForeignKey(
                        name: "FK_MonHocs_Khois_MaKhoi",
                        column: x => x.MaKhoi,
                        principalTable: "Khois",
                        principalColumn: "MaKhoi",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HocKys",
                columns: table => new
                {
                    MaHocKy = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenHocKy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaNamHoc = table.Column<int>(type: "int", nullable: false),
                    TuNgay = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DenNgay = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocKys", x => x.MaHocKy);
                    table.ForeignKey(
                        name: "FK_HocKys_NamHocs_MaNamHoc",
                        column: x => x.MaNamHoc,
                        principalTable: "NamHocs",
                        principalColumn: "MaNamHoc",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiaoViens",
                columns: table => new
                {
                    MaGV = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<bool>(type: "bit", nullable: false),
                    SDT = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TrinhDo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ChuyenMon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaND = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoViens", x => x.MaGV);
                    table.ForeignKey(
                        name: "FK_GiaoViens_NguoiDungs_MaND",
                        column: x => x.MaND,
                        principalTable: "NguoiDungs",
                        principalColumn: "MaND");
                });

            migrationBuilder.CreateTable(
                name: "HocSinhs",
                columns: table => new
                {
                    MaHS = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<bool>(type: "bit", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TenPhuHuynh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SDTPhuHuynh = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaND = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocSinhs", x => x.MaHS);
                    table.ForeignKey(
                        name: "FK_HocSinhs_NguoiDungs_MaND",
                        column: x => x.MaND,
                        principalTable: "NguoiDungs",
                        principalColumn: "MaND");
                });

            migrationBuilder.CreateTable(
                name: "Lops",
                columns: table => new
                {
                    MaLop = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenLop = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaKhoi = table.Column<int>(type: "int", nullable: false),
                    MaNamHoc = table.Column<int>(type: "int", nullable: false),
                    MaGVCN = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lops", x => x.MaLop);
                    table.ForeignKey(
                        name: "FK_Lops_GiaoViens_MaGVCN",
                        column: x => x.MaGVCN,
                        principalTable: "GiaoViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lops_Khois_MaKhoi",
                        column: x => x.MaKhoi,
                        principalTable: "Khois",
                        principalColumn: "MaKhoi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lops_NamHocs_MaNamHoc",
                        column: x => x.MaNamHoc,
                        principalTable: "NamHocs",
                        principalColumn: "MaNamHoc",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BangDiems",
                columns: table => new
                {
                    MaDiem = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHS = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaMon = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MaHocKy = table.Column<int>(type: "int", nullable: false),
                    DiemGiuaKy = table.Column<double>(type: "float", nullable: true),
                    DiemCuoiKy = table.Column<double>(type: "float", nullable: true),
                    MucDanhGia = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    NhanXetRieng = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangDiems", x => x.MaDiem);
                    table.ForeignKey(
                        name: "FK_BangDiems_HocKys_MaHocKy",
                        column: x => x.MaHocKy,
                        principalTable: "HocKys",
                        principalColumn: "MaHocKy",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BangDiems_HocSinhs_MaHS",
                        column: x => x.MaHS,
                        principalTable: "HocSinhs",
                        principalColumn: "MaHS",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BangDiems_MonHocs_MaMon",
                        column: x => x.MaMon,
                        principalTable: "MonHocs",
                        principalColumn: "MaMon",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DanhGiaTongHops",
                columns: table => new
                {
                    MaDG = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHS = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaHocKy = table.Column<int>(type: "int", nullable: false),
                    NangLuc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PhamChat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NhanXetChung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KhenThuong = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrangThaiLenLop = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGiaTongHops", x => x.MaDG);
                    table.ForeignKey(
                        name: "FK_DanhGiaTongHops_HocKys_MaHocKy",
                        column: x => x.MaHocKy,
                        principalTable: "HocKys",
                        principalColumn: "MaHocKy",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhGiaTongHops_HocSinhs_MaHS",
                        column: x => x.MaHS,
                        principalTable: "HocSinhs",
                        principalColumn: "MaHS",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhanCongGiangDays",
                columns: table => new
                {
                    MaPC = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaGV = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaLop = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaMon = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MaHocKy = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanCongGiangDays", x => x.MaPC);
                    table.ForeignKey(
                        name: "FK_PhanCongGiangDays_GiaoViens_MaGV",
                        column: x => x.MaGV,
                        principalTable: "GiaoViens",
                        principalColumn: "MaGV",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhanCongGiangDays_HocKys_MaHocKy",
                        column: x => x.MaHocKy,
                        principalTable: "HocKys",
                        principalColumn: "MaHocKy",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhanCongGiangDays_Lops_MaLop",
                        column: x => x.MaLop,
                        principalTable: "Lops",
                        principalColumn: "MaLop",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhanCongGiangDays_MonHocs_MaMon",
                        column: x => x.MaMon,
                        principalTable: "MonHocs",
                        principalColumn: "MaMon",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhanLops",
                columns: table => new
                {
                    MaHS = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaNamHoc = table.Column<int>(type: "int", nullable: false),
                    MaLop = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanLops", x => new { x.MaHS, x.MaNamHoc });
                    table.ForeignKey(
                        name: "FK_PhanLops_HocSinhs_MaHS",
                        column: x => x.MaHS,
                        principalTable: "HocSinhs",
                        principalColumn: "MaHS",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhanLops_Lops_MaLop",
                        column: x => x.MaLop,
                        principalTable: "Lops",
                        principalColumn: "MaLop",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhanLops_NamHocs_MaNamHoc",
                        column: x => x.MaNamHoc,
                        principalTable: "NamHocs",
                        principalColumn: "MaNamHoc",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BangDiems_MaHocKy",
                table: "BangDiems",
                column: "MaHocKy");

            migrationBuilder.CreateIndex(
                name: "IX_BangDiems_MaHS_MaMon_MaHocKy",
                table: "BangDiems",
                columns: new[] { "MaHS", "MaMon", "MaHocKy" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BangDiems_MaMon",
                table: "BangDiems",
                column: "MaMon");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaTongHops_MaHocKy",
                table: "DanhGiaTongHops",
                column: "MaHocKy");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaTongHops_MaHS_MaHocKy",
                table: "DanhGiaTongHops",
                columns: new[] { "MaHS", "MaHocKy" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GiaoViens_MaND",
                table: "GiaoViens",
                column: "MaND");

            migrationBuilder.CreateIndex(
                name: "IX_HocKys_MaNamHoc",
                table: "HocKys",
                column: "MaNamHoc");

            migrationBuilder.CreateIndex(
                name: "IX_HocKys_TenHocKy_MaNamHoc",
                table: "HocKys",
                columns: new[] { "TenHocKy", "MaNamHoc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HocSinhs_MaND",
                table: "HocSinhs",
                column: "MaND");

            migrationBuilder.CreateIndex(
                name: "IX_Lops_MaGVCN",
                table: "Lops",
                column: "MaGVCN");

            migrationBuilder.CreateIndex(
                name: "IX_Lops_MaKhoi",
                table: "Lops",
                column: "MaKhoi");

            migrationBuilder.CreateIndex(
                name: "IX_Lops_MaNamHoc",
                table: "Lops",
                column: "MaNamHoc");

            migrationBuilder.CreateIndex(
                name: "IX_Lops_TenLop_MaNamHoc",
                table: "Lops",
                columns: new[] { "TenLop", "MaNamHoc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MonHocs_MaKhoi",
                table: "MonHocs",
                column: "MaKhoi");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDungs_TaiKhoan",
                table: "NguoiDungs",
                column: "TaiKhoan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongGiangDays_MaGV",
                table: "PhanCongGiangDays",
                column: "MaGV");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongGiangDays_MaHocKy",
                table: "PhanCongGiangDays",
                column: "MaHocKy");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongGiangDays_MaLop_MaMon_MaHocKy",
                table: "PhanCongGiangDays",
                columns: new[] { "MaLop", "MaMon", "MaHocKy" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongGiangDays_MaMon",
                table: "PhanCongGiangDays",
                column: "MaMon");

            migrationBuilder.CreateIndex(
                name: "IX_PhanLops_MaLop",
                table: "PhanLops",
                column: "MaLop");

            migrationBuilder.CreateIndex(
                name: "IX_PhanLops_MaNamHoc",
                table: "PhanLops",
                column: "MaNamHoc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BangDiems");

            migrationBuilder.DropTable(
                name: "DanhGiaTongHops");

            migrationBuilder.DropTable(
                name: "PhanCongGiangDays");

            migrationBuilder.DropTable(
                name: "PhanLops");

            migrationBuilder.DropTable(
                name: "HocKys");

            migrationBuilder.DropTable(
                name: "MonHocs");

            migrationBuilder.DropTable(
                name: "HocSinhs");

            migrationBuilder.DropTable(
                name: "Lops");

            migrationBuilder.DropTable(
                name: "GiaoViens");

            migrationBuilder.DropTable(
                name: "Khois");

            migrationBuilder.DropTable(
                name: "NamHocs");

            migrationBuilder.DropTable(
                name: "NguoiDungs");
        }
    }
}
