using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTruongTieuHoc.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAccountRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaiKhoans_GiaoViens_GiaoVienID",
                table: "TaiKhoans");

            migrationBuilder.DropForeignKey(
                name: "FK_TaiKhoans_HocSinhs_HocSinhID",
                table: "TaiKhoans");

            migrationBuilder.DropIndex(
                name: "IX_TaiKhoans_GiaoVienID",
                table: "TaiKhoans");

            migrationBuilder.DropIndex(
                name: "IX_TaiKhoans_HocSinhID",
                table: "TaiKhoans");

            migrationBuilder.DropColumn(
                name: "GiaoVienID",
                table: "TaiKhoans");

            migrationBuilder.DropColumn(
                name: "HocSinhID",
                table: "TaiKhoans");

            migrationBuilder.AddColumn<int>(
                name: "TaiKhoanID",
                table: "HocSinhs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaiKhoanID",
                table: "GiaoViens",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HocSinhs_TaiKhoanID",
                table: "HocSinhs",
                column: "TaiKhoanID");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoViens_TaiKhoanID",
                table: "GiaoViens",
                column: "TaiKhoanID");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoViens_TaiKhoans_TaiKhoanID",
                table: "GiaoViens",
                column: "TaiKhoanID",
                principalTable: "TaiKhoans",
                principalColumn: "TaiKhoanID");

            migrationBuilder.AddForeignKey(
                name: "FK_HocSinhs_TaiKhoans_TaiKhoanID",
                table: "HocSinhs",
                column: "TaiKhoanID",
                principalTable: "TaiKhoans",
                principalColumn: "TaiKhoanID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GiaoViens_TaiKhoans_TaiKhoanID",
                table: "GiaoViens");

            migrationBuilder.DropForeignKey(
                name: "FK_HocSinhs_TaiKhoans_TaiKhoanID",
                table: "HocSinhs");

            migrationBuilder.DropIndex(
                name: "IX_HocSinhs_TaiKhoanID",
                table: "HocSinhs");

            migrationBuilder.DropIndex(
                name: "IX_GiaoViens_TaiKhoanID",
                table: "GiaoViens");

            migrationBuilder.DropColumn(
                name: "TaiKhoanID",
                table: "HocSinhs");

            migrationBuilder.DropColumn(
                name: "TaiKhoanID",
                table: "GiaoViens");

            migrationBuilder.AddColumn<int>(
                name: "GiaoVienID",
                table: "TaiKhoans",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HocSinhID",
                table: "TaiKhoans",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoans_GiaoVienID",
                table: "TaiKhoans",
                column: "GiaoVienID");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoans_HocSinhID",
                table: "TaiKhoans",
                column: "HocSinhID");

            migrationBuilder.AddForeignKey(
                name: "FK_TaiKhoans_GiaoViens_GiaoVienID",
                table: "TaiKhoans",
                column: "GiaoVienID",
                principalTable: "GiaoViens",
                principalColumn: "GiaoVienID");

            migrationBuilder.AddForeignKey(
                name: "FK_TaiKhoans_HocSinhs_HocSinhID",
                table: "TaiKhoans",
                column: "HocSinhID",
                principalTable: "HocSinhs",
                principalColumn: "HocSinhID");
        }
    }
}
