using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanDoDienTu.Migrations
{
    /// <inheritdoc />
    public partial class InitDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChatLieus",
                columns: table => new
                {
                    MaChatLieu = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenChatLieu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatLieus", x => x.MaChatLieu);
                });

            migrationBuilder.CreateTable(
                name: "HangSanXuats",
                columns: table => new
                {
                    MaHangSX = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenHangSX = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaNuocThuongHieu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangSanXuats", x => x.MaHangSX);
                });

            migrationBuilder.CreateTable(
                name: "KichThuocs",
                columns: table => new
                {
                    MaKichThuocSP = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    KichThuocSP = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KichThuocs", x => x.MaKichThuocSP);
                });

            migrationBuilder.CreateTable(
                name: "LoaiDacTinhs",
                columns: table => new
                {
                    MaDT = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenLoaiDT = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiDacTinhs", x => x.MaDT);
                });

            migrationBuilder.CreateTable(
                name: "LoaiSanPhams",
                columns: table => new
                {
                    MaLoaiSp = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoaiSp = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiSanPhams", x => x.MaLoaiSp);
                });

            migrationBuilder.CreateTable(
                name: "MauSacs",
                columns: table => new
                {
                    MaMauSac = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenMauSac = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MauSacs", x => x.MaMauSac);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDungs",
                columns: table => new
                {
                    UserName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoaiUser = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungs", x => x.UserName);
                });

            migrationBuilder.CreateTable(
                name: "DanhMucSanPhams",
                columns: table => new
                {
                    MaSP = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenSP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CanNang = table.Column<float>(type: "real", nullable: false),
                    MaDacTinh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WebSite = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayDang = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    NgayChinhSua = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ThoiGianBaoHanh = table.Column<int>(type: "int", nullable: false),
                    GioiThieuSanPham = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChieuKhau = table.Column<float>(type: "real", nullable: false),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaLonNhat = table.Column<float>(type: "real", nullable: false),
                    GiaNhoNhat = table.Column<float>(type: "real", nullable: false),
                    MaChatLieu = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaLoaiSp = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaDT = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaHangSX = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucSanPhams", x => x.MaSP);
                    table.ForeignKey(
                        name: "FK_DanhMucSanPhams_ChatLieus_MaChatLieu",
                        column: x => x.MaChatLieu,
                        principalTable: "ChatLieus",
                        principalColumn: "MaChatLieu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhMucSanPhams_HangSanXuats_MaHangSX",
                        column: x => x.MaHangSX,
                        principalTable: "HangSanXuats",
                        principalColumn: "MaHangSX",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhMucSanPhams_LoaiDacTinhs_MaDT",
                        column: x => x.MaDT,
                        principalTable: "LoaiDacTinhs",
                        principalColumn: "MaDT",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhMucSanPhams_LoaiSanPhams_MaLoaiSp",
                        column: x => x.MaLoaiSp,
                        principalTable: "LoaiSanPhams",
                        principalColumn: "MaLoaiSp",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KhachHangs",
                columns: table => new
                {
                    MaKhachHang = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenKhachHang = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoaiKhachHang = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhachHangs", x => x.MaKhachHang);
                    table.ForeignKey(
                        name: "FK_KhachHangs_NguoiDungs_UserName",
                        column: x => x.UserName,
                        principalTable: "NguoiDungs",
                        principalColumn: "UserName",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NhanViens",
                columns: table => new
                {
                    MaNhanVien = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenNhanVien = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoDienThoai1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChucVu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanViens", x => x.MaNhanVien);
                    table.ForeignKey(
                        name: "FK_NhanViens_NguoiDungs_UserName",
                        column: x => x.UserName,
                        principalTable: "NguoiDungs",
                        principalColumn: "UserName",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AnhSanPhams",
                columns: table => new
                {
                    IDFileAnh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ViTriLuu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaSP = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnhSanPhams", x => x.IDFileAnh);
                    table.ForeignKey(
                        name: "FK_AnhSanPhams_DanhMucSanPhams_MaSP",
                        column: x => x.MaSP,
                        principalTable: "DanhMucSanPhams",
                        principalColumn: "MaSP",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietSanPhams",
                columns: table => new
                {
                    MaChiTietSanPham = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Video = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaBan = table.Column<float>(type: "real", nullable: false),
                    GiamGia = table.Column<float>(type: "real", nullable: false),
                    soLuongTon = table.Column<int>(type: "int", nullable: false),
                    MaMauSac = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaKhichThuoc = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaSP = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietSanPhams", x => x.MaChiTietSanPham);
                    table.ForeignKey(
                        name: "FK_ChiTietSanPhams_DanhMucSanPhams_MaSP",
                        column: x => x.MaSP,
                        principalTable: "DanhMucSanPhams",
                        principalColumn: "MaSP",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietSanPhams_KichThuocs_MaKhichThuoc",
                        column: x => x.MaKhichThuoc,
                        principalTable: "KichThuocs",
                        principalColumn: "MaKichThuocSP",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietSanPhams_MauSacs_MaMauSac",
                        column: x => x.MaMauSac,
                        principalTable: "MauSacs",
                        principalColumn: "MaMauSac",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThongTinChiTietSps",
                columns: table => new
                {
                    MaThongTin = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenTT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiDUngTT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaSP = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThongTinChiTietSps", x => x.MaThongTin);
                    table.ForeignKey(
                        name: "FK_ThongTinChiTietSps_DanhMucSanPhams_MaSP",
                        column: x => x.MaSP,
                        principalTable: "DanhMucSanPhams",
                        principalColumn: "MaSP",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoaDons",
                columns: table => new
                {
                    MaHoaDon = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayTaoHoaDon = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TongTien = table.Column<float>(type: "real", nullable: false),
                    GiamGia = table.Column<float>(type: "real", nullable: false),
                    PhuongThucThanhToan = table.Column<int>(type: "int", nullable: false),
                    MaSoThue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThongTinThue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaKhachHang = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaNhanVien = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDons", x => x.MaHoaDon);
                    table.ForeignKey(
                        name: "FK_HoaDons_KhachHangs_MaKhachHang",
                        column: x => x.MaKhachHang,
                        principalTable: "KhachHangs",
                        principalColumn: "MaKhachHang",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoaDons_NhanViens_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NhanViens",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnhChiTietSanPhams",
                columns: table => new
                {
                    TenFileAnh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ViTri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaChiTietSanPham = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnhChiTietSanPhams", x => x.TenFileAnh);
                    table.ForeignKey(
                        name: "FK_AnhChiTietSanPhams_ChiTietSanPhams_MaChiTietSanPham",
                        column: x => x.MaChiTietSanPham,
                        principalTable: "ChiTietSanPhams",
                        principalColumn: "MaChiTietSanPham",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    IdComment = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoiDungId = table.Column<int>(type: "int", nullable: false),
                    NgayDang = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaChiTietSanPham = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.IdComment);
                    table.ForeignKey(
                        name: "FK_Comments_ChiTietSanPhams_MaChiTietSanPham",
                        column: x => x.MaChiTietSanPham,
                        principalTable: "ChiTietSanPhams",
                        principalColumn: "MaChiTietSanPham",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comments_NguoiDungs_UserName",
                        column: x => x.UserName,
                        principalTable: "NguoiDungs",
                        principalColumn: "UserName",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietHoaDons",
                columns: table => new
                {
                    MaHoaDon = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaChiTietSanPham = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SoLuongBan = table.Column<int>(type: "int", nullable: false),
                    GiaBan = table.Column<float>(type: "real", nullable: false),
                    GiamGia = table.Column<float>(type: "real", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietHoaDons", x => new { x.MaHoaDon, x.MaChiTietSanPham });
                    table.ForeignKey(
                        name: "FK_ChiTietHoaDons_ChiTietSanPhams_MaChiTietSanPham",
                        column: x => x.MaChiTietSanPham,
                        principalTable: "ChiTietSanPhams",
                        principalColumn: "MaChiTietSanPham",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietHoaDons_HoaDons_MaHoaDon",
                        column: x => x.MaHoaDon,
                        principalTable: "HoaDons",
                        principalColumn: "MaHoaDon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnhChiTietSanPhams_MaChiTietSanPham",
                table: "AnhChiTietSanPhams",
                column: "MaChiTietSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_AnhSanPhams_MaSP",
                table: "AnhSanPhams",
                column: "MaSP");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietHoaDons_MaChiTietSanPham",
                table: "ChiTietHoaDons",
                column: "MaChiTietSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietSanPhams_MaKhichThuoc",
                table: "ChiTietSanPhams",
                column: "MaKhichThuoc");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietSanPhams_MaMauSac",
                table: "ChiTietSanPhams",
                column: "MaMauSac");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietSanPhams_MaSP",
                table: "ChiTietSanPhams",
                column: "MaSP");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_MaChiTietSanPham",
                table: "Comments",
                column: "MaChiTietSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserName",
                table: "Comments",
                column: "UserName");

            migrationBuilder.CreateIndex(
                name: "IX_DanhMucSanPhams_MaChatLieu",
                table: "DanhMucSanPhams",
                column: "MaChatLieu");

            migrationBuilder.CreateIndex(
                name: "IX_DanhMucSanPhams_MaDT",
                table: "DanhMucSanPhams",
                column: "MaDT");

            migrationBuilder.CreateIndex(
                name: "IX_DanhMucSanPhams_MaHangSX",
                table: "DanhMucSanPhams",
                column: "MaHangSX");

            migrationBuilder.CreateIndex(
                name: "IX_DanhMucSanPhams_MaLoaiSp",
                table: "DanhMucSanPhams",
                column: "MaLoaiSp");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDons_MaKhachHang",
                table: "HoaDons",
                column: "MaKhachHang");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDons_MaNhanVien",
                table: "HoaDons",
                column: "MaNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_KhachHangs_UserName",
                table: "KhachHangs",
                column: "UserName");

            migrationBuilder.CreateIndex(
                name: "IX_NhanViens_UserName",
                table: "NhanViens",
                column: "UserName");

            migrationBuilder.CreateIndex(
                name: "IX_ThongTinChiTietSps_MaSP",
                table: "ThongTinChiTietSps",
                column: "MaSP");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnhChiTietSanPhams");

            migrationBuilder.DropTable(
                name: "AnhSanPhams");

            migrationBuilder.DropTable(
                name: "ChiTietHoaDons");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "ThongTinChiTietSps");

            migrationBuilder.DropTable(
                name: "HoaDons");

            migrationBuilder.DropTable(
                name: "ChiTietSanPhams");

            migrationBuilder.DropTable(
                name: "KhachHangs");

            migrationBuilder.DropTable(
                name: "NhanViens");

            migrationBuilder.DropTable(
                name: "DanhMucSanPhams");

            migrationBuilder.DropTable(
                name: "KichThuocs");

            migrationBuilder.DropTable(
                name: "MauSacs");

            migrationBuilder.DropTable(
                name: "NguoiDungs");

            migrationBuilder.DropTable(
                name: "ChatLieus");

            migrationBuilder.DropTable(
                name: "HangSanXuats");

            migrationBuilder.DropTable(
                name: "LoaiDacTinhs");

            migrationBuilder.DropTable(
                name: "LoaiSanPhams");
        }
    }
}
