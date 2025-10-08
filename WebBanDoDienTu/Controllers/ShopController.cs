using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Infrastructure;
using WebBanDoDienTu.Models;
using WebBanDoDienTu.Models.Authentication;
using WebBanDoDienTu.ViewModels;
using X.PagedList;

namespace WebBanDoDienTu.Controllers
{
    public class ShopController : Controller
    {
        public Cart? Cart { get; set; }
        private readonly WebDbContext _context;

        public ShopController(WebDbContext context)
        {

            _context = context;
        }
        public IActionResult Index()
        {
            float chietKhau = 20;
            var lsSanPham = _context.DanhMucSanPhams.AsNoTracking().Where(x => x.ChieuKhau > chietKhau).OrderBy(x => x.TenSP);
            List<DanhMucSanPham> lts = lsSanPham.ToList();
            return View(lts);
        }

        public IActionResult SanPhamTheoLoai(string maLoai, int? page)
        {
            int pageSize = 3;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var lsSanPham = _context.DanhMucSanPhams.AsNoTracking().Where(x => x.MaLoaiSp == maLoai).OrderBy(x => x.TenSP);
            PagedList<DanhMucSanPham> lst = new PagedList<DanhMucSanPham>(lsSanPham, pageNumber, pageSize);
            ViewBag.maLoai = maLoai;

            return View(lst);

        }
        public class PriceRange
        {
            public int Min { get; set; }
            public int Max { get; set; }
        }
        [HttpPost]
        public IActionResult GetFilteredProducts([FromBody] FilterData filterData)
        {
            var filteredProducts = _context.ChiTietSanPhams.ToList();
            if (filterData.PriceRanges != null && filterData.PriceRanges.Count > 0 && !filterData.PriceRanges.Contains("all"))
            {
                List<PriceRange> priceRanges = new List<PriceRange>();
                foreach (var range in filterData.PriceRanges)
                {
                    var value = range.Split("-").ToArray();
                    PriceRange priceRange = new PriceRange();
                    priceRange.Min = Int32.Parse(value[0]);
                    priceRange.Max = Int32.Parse(value[1]);
                    priceRanges.Add(priceRange);
                }
                filteredProducts = filteredProducts.Where(p => priceRanges.Any(r => p.GiaBan > r.Min && p.GiaBan <= r.Max)).ToList();
            }
            if (filterData.Colors != null && filterData.Colors.Count > 0 && !filterData.Colors.Contains("all"))
            {
                filteredProducts = filteredProducts.Where(p => filterData.Colors.Contains(p.MaMauSac)).ToList();
            }
            if (filterData.Types != null && filterData.Types.Count > 0 && !filterData.Types.Contains("all"))
            {
                filteredProducts = filteredProducts.Where(p => filterData.Types.Contains(p.Video)).ToList();
             

            }
            /// size la pro promax
            if (filterData.Sizes != null && filterData.Sizes.Count > 0 && !filterData.Sizes.Contains("all"))
            {
                filteredProducts = filteredProducts.Where(p => filterData.Sizes.Contains(p.MaKhichThuoc)).ToList();


            }
            return PartialView("_ReturnProduct", filteredProducts);
            
        }
        [HttpPost]
        //[Authentication]
        public IActionResult GetInfo([FromBody] FilterData2 filterData2)
        {

            NguoiDung ng = new NguoiDung();
            var userNameS = _context.NguoiDungs.AsNoTracking().Where(x => x.UserName == filterData2.Email).OrderBy(x => x.UserName).FirstOrDefault();
            //if (userNameS == null)
            //{
            //    ng.UserName = filterData2.Email;
            //    if (filterData2.Pass != null)
            //    {
            //        ng.Password = filterData2.Pass;
            //    }
            //    ng.LoaiUser = 0;
            //    _context.NguoiDungs.Add(ng);
            //    _context.SaveChanges();

            //}


            //var kHs = _context.KhachHangs.AsNoTracking().Where(x => x.UserName == filterData2.Email).OrderBy(x => x.UserName);
            //if (!kHs.Any())
            //{
            //    KhachHang kh = new KhachHang();
            //    var khId = _context.KhachHangs.AsNoTracking().OrderByDescending(x => x.MaKhachHang);
            //    if (khId.Any())
            //    {
            //        int max = 0;
            //        foreach (var item in khId)
            //        {
            //            var text = item.MaKhachHang.ToString();
            //            text = text.Replace("KH", "");
            //            int number = Int32.Parse(text);
            //            int numberNext = number + 1;
            //            if (numberNext > max)
            //            {
            //                max = numberNext;
            //            }
            //        }
            //        kh.MaKhachHang = "KH" + max;
            //        kh.UserName = filterData2.Email;
            //        kh.TenKhachHang = filterData2.Name;
            //        kh.NgaySinh = DateTime.Now;
            //        kh.SoDienThoai = filterData2.Phone;
            //        kh.DiaChi = filterData2.Address;
            //        kh.LoaiKhachHang = "L1";
            //        kh.AnhDaiDien = "None";
            //        kh.GhiChu = filterData2.City;
            //        _context.KhachHangs.Add(kh);
            //        _context.SaveChanges();
            //    }
            //    else
            //    {
            //        kh.MaKhachHang = "KH1";
            //        kh.UserName = filterData2.Email;
            //        kh.TenKhachHang = filterData2.Name;
            //        kh.NgaySinh = DateTime.Now;
            //        kh.SoDienThoai = filterData2.Phone;
            //        kh.DiaChi = filterData2.Address;
            //        kh.LoaiKhachHang = "L1";
            //        kh.AnhDaiDien = "None";
            //        kh.GhiChu = filterData2.City;
            //        _context.KhachHangs.Add(kh);
            //        _context.SaveChanges();
            //    }
            //}
            //var makh = kHs.FirstOrDefault();
          
           
            var user = HttpContext.Session.GetString("UserName");
            var us = _context.KhachHangs.AsNoTracking().Where(x => x.UserName == user).FirstOrDefault();
            HoaDon hd = new HoaDon();
            var hdId = _context.HoaDons.AsNoTracking().OrderByDescending(x => x.MaHoaDon);
            if (hdId.Any())
            {
                int max = 0;
                foreach (var item in hdId)
                {
                    var text = item.MaHoaDon.ToString();
                    text = text.Replace("HD", "");
                    int number = Int32.Parse(text);
                    int numberNext = number + 1;
                    if (numberNext > max)
                    {
                        max = numberNext;
                    }
                }
                hd.MaHoaDon = "HD" + max;
                hd.NgayTaoHoaDon = DateTime.Now;
                hd.MaNhanVien = "N1";
                string money = filterData2.Total.Replace(".", "");
                hd.TongTien = Int32.Parse(money);
                if (filterData2.Ck == null)
                {
                    hd.PhuongThucThanhToan = 0;
                }
                else
                {
                    hd.PhuongThucThanhToan = 1;
                }
                hd.MaKhachHang = us.MaKhachHang;
                hd.MaSoThue = filterData2.Address;
                hd.ThongTinThue = filterData2.Phone + " / " + filterData2.Name + " / " + filterData2.LastName + " / " + filterData2.City;
                hd.GhiChu = filterData2.Note + " / " + filterData2.Email;
            }
            else
            {
                hd.MaHoaDon = "HD1";
                hd.NgayTaoHoaDon = DateTime.Now;
                hd.MaNhanVien = "N1";
                string money = filterData2.Total.Replace(".", "");
                hd.TongTien = Int32.Parse(money);
                if (filterData2.Ck == null)
                {
                    hd.PhuongThucThanhToan = 0;
                }
                else
                {
                    hd.PhuongThucThanhToan = 1;
                }
                hd.MaKhachHang = us.MaKhachHang;
                hd.MaSoThue = filterData2.Address;
                hd.ThongTinThue = filterData2.Phone + filterData2.NameP;
                Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
                
                hd.GhiChu = filterData2.Note;
            }

            ChiTietHoaDon cthd = new ChiTietHoaDon();
            cthd.MaHoaDon = hd.MaHoaDon;
            _context.HoaDons.Add(hd);
            _context.SaveChanges();
                
            Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
            foreach (var line in Cart?.Lines ?? Enumerable.Empty<CartLine>())
            {
 
                var chhdId = _context.ChiTietHoaDons.AsNoTracking().OrderByDescending(x => x.MaChiTietSanPham);

                   
                var cthdSP = _context.ChiTietSanPhams.AsNoTracking().Where(p => p.MaSP == line.danhMucSanPham.MaSP).FirstOrDefault();
                cthd.MaChiTietSanPham = cthdSP.MaChiTietSanPham;
                //string money1 = filterData2.Total.Replace(".", "");
               
                //cthd.GiaBan = Int32.Parse(money1);
                var moneyEach = line.danhMucSanPham.GiaNhoNhat * line.Quantity;
                cthd.GiaBan = moneyEach;
                cthd.GiamGia = 0;

                cthd.GhiChu = "0";
                cthd.SoLuongBan = line.Quantity;
                _context.ChiTietHoaDons.Add(cthd);
                _context.SaveChanges();
            }
            Cart.Clear();
            Cart.Lines.Clear();
            //return Redirect("/HoaDon/DanhSachHoaDon");
            return Content("Done");
        }

    } 
} 
