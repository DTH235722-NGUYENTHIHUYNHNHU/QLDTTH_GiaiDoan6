using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTruongTieuHoc.Migrations
{
    /// <inheritdoc />
    public partial class InitDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MonHocs",
                columns: table => new
                {
                    MonHocID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaMon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenMon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonHocs", x => x.MonHocID);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenRole = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "GiaoViens",
                columns: table => new
                {
                    GiaoVienID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MonHocID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoViens", x => x.GiaoVienID);
                    table.ForeignKey(
                        name: "FK_GiaoViens_MonHocs_MonHocID",
                        column: x => x.MonHocID,
                        principalTable: "MonHocs",
                        principalColumn: "MonHocID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Lops",
                columns: table => new
                {
                    LopID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLop = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaoVienChuNhiemID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lops", x => x.LopID);
                    table.ForeignKey(
                        name: "FK_Lops_GiaoViens_GiaoVienChuNhiemID",
                        column: x => x.GiaoVienChuNhiemID,
                        principalTable: "GiaoViens",
                        principalColumn: "GiaoVienID");
                });

            migrationBuilder.CreateTable(
                name: "HocSinhs",
                columns: table => new
                {
                    HocSinhID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHS = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioiTinh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LopID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocSinhs", x => x.HocSinhID);
                    table.ForeignKey(
                        name: "FK_HocSinhs_Lops_LopID",
                        column: x => x.LopID,
                        principalTable: "Lops",
                        principalColumn: "LopID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BangDiems",
                columns: table => new
                {
                    BangDiemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocSinhID = table.Column<int>(type: "int", nullable: false),
                    MonHocID = table.Column<int>(type: "int", nullable: false),
                    Diem = table.Column<double>(type: "float", nullable: false),
                    HocKy = table.Column<int>(type: "int", nullable: false),
                    NamHoc = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BangDiems", x => x.BangDiemID);
                    table.ForeignKey(
                        name: "FK_BangDiems_HocSinhs_HocSinhID",
                        column: x => x.HocSinhID,
                        principalTable: "HocSinhs",
                        principalColumn: "HocSinhID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BangDiems_MonHocs_MonHocID",
                        column: x => x.MonHocID,
                        principalTable: "MonHocs",
                        principalColumn: "MonHocID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoans",
                columns: table => new
                {
                    TaiKhoanID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    GiaoVienID = table.Column<int>(type: "int", nullable: true),
                    HocSinhID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoans", x => x.TaiKhoanID);
                    table.ForeignKey(
                        name: "FK_TaiKhoans_GiaoViens_GiaoVienID",
                        column: x => x.GiaoVienID,
                        principalTable: "GiaoViens",
                        principalColumn: "GiaoVienID");
                    table.ForeignKey(
                        name: "FK_TaiKhoans_HocSinhs_HocSinhID",
                        column: x => x.HocSinhID,
                        principalTable: "HocSinhs",
                        principalColumn: "HocSinhID");
                    table.ForeignKey(
                        name: "FK_TaiKhoans_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BangDiems_HocSinhID",
                table: "BangDiems",
                column: "HocSinhID");

            migrationBuilder.CreateIndex(
                name: "IX_BangDiems_MonHocID",
                table: "BangDiems",
                column: "MonHocID");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoViens_MonHocID",
                table: "GiaoViens",
                column: "MonHocID");

            migrationBuilder.CreateIndex(
                name: "IX_HocSinhs_LopID",
                table: "HocSinhs",
                column: "LopID");

            migrationBuilder.CreateIndex(
                name: "IX_Lops_GiaoVienChuNhiemID",
                table: "Lops",
                column: "GiaoVienChuNhiemID");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoans_GiaoVienID",
                table: "TaiKhoans",
                column: "GiaoVienID");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoans_HocSinhID",
                table: "TaiKhoans",
                column: "HocSinhID");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoans_RoleID",
                table: "TaiKhoans",
                column: "RoleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BangDiems");

            migrationBuilder.DropTable(
                name: "TaiKhoans");

            migrationBuilder.DropTable(
                name: "HocSinhs");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Lops");

            migrationBuilder.DropTable(
                name: "GiaoViens");

            migrationBuilder.DropTable(
                name: "MonHocs");
        }
    }
}
