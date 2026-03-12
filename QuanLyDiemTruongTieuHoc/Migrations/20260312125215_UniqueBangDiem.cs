using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTruongTieuHoc.Migrations
{
    /// <inheritdoc />
    public partial class UniqueBangDiem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BangDiems_HocSinhID",
                table: "BangDiems");

            migrationBuilder.CreateIndex(
                name: "IX_BangDiems_HocSinhID_MonHocID_HocKy_NamHoc",
                table: "BangDiems",
                columns: new[] { "HocSinhID", "MonHocID", "HocKy", "NamHoc" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BangDiems_HocSinhID_MonHocID_HocKy_NamHoc",
                table: "BangDiems");

            migrationBuilder.CreateIndex(
                name: "IX_BangDiems_HocSinhID",
                table: "BangDiems",
                column: "HocSinhID");
        }
    }
}
