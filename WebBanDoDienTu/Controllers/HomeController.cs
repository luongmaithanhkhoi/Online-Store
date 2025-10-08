using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Models;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Resposity;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using WebBanDoDienTu.ViewModels;
using WebBanDoDienTu.Models.Authentication;
using Azure;
using WebBanDoDienTu.Infrastructure;

namespace WebBanDoDienTu.Controllers
{
	public class HomeController : Controller
	{
        private readonly ILogger<HomeController> _logger;
        public Cart? Cart { get; set; }
        public  WebDbContext db = new WebDbContext();
		private readonly WebDbContext _context;

		public HomeController(WebDbContext context, ILogger<HomeController> logger)
		{
			_logger = logger;
			_context = context;
		}
        //[Authentication]

        public IActionResult Index(int? page)
		{

			int pageSize = 16;
			int pageNumber = page ==null || page < 0 ? 1: page.Value;
			var lsSanPham = _context.DanhMucSanPhams.AsNoTracking().OrderBy(x=>x.TenSP);
			PagedList<DanhMucSanPham> lst = new PagedList<DanhMucSanPham>(lsSanPham, pageNumber, pageSize);
			return View(lst);
		}

       
        //[Authentication]
        public IActionResult SanPhamTheoLoai(string maLoai, int? page)
		{
            int pageSize = 16;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var lsSanPham = _context.DanhMucSanPhams.AsNoTracking().Where(x => x.MaLoaiSp == maLoai).OrderBy(x => x.TenSP);
            PagedList<DanhMucSanPham> lst = new PagedList<DanhMucSanPham>(lsSanPham, pageNumber, pageSize);
            ViewBag.maLoai = maLoai;

            return View(lst);

        }
        //private ActionResult GetData(int? page )
        //{
        //          int pageSize = 8;
        //          int pageNumber = page == null || page < 0 ? 1 : page.Value;
        //	return View
        //      }
        //[Authentication]
        public IActionResult SanPhamTheoLink(string maLoai, int? page)
        {
            int pageSize = 16;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
			
            if (maLoai == null)
            {
                var lsSanPham = _context.DanhMucSanPhams.AsNoTracking().OrderBy(x => x.TenSP);
                PagedList<DanhMucSanPham> lst = new PagedList<DanhMucSanPham>(lsSanPham, pageNumber, pageSize);
                return View(lst);
            } else
			{
                var lsSanPham = _context.DanhMucSanPhams.AsNoTracking()
               .Where(x => x.MaLoaiSp == maLoai).OrderBy(x => x.TenSP);
                PagedList<DanhMucSanPham> lst = new PagedList<DanhMucSanPham>(lsSanPham, pageNumber, pageSize);
                ViewBag.maLoai = maLoai;
               
                return View(lst);
            }
           

        }
        //[Authentication]
        public IActionResult ChiTietSP(string maSP) 
		{ 
			var sp = _context.DanhMucSanPhams.SingleOrDefault(x=>x.MaSP == maSP);
			var anhSP = _context.AnhSanPhams.Where(x=>x.MaSP==maSP).ToList();
			ViewBag.anhSP = anhSP;
            return View(sp); 
		}
        //[Authentication]
        public IActionResult ProductDetail(string maSP)
		{
            
            var sp = _context.DanhMucSanPhams.SingleOrDefault(x => x.MaSP == maSP);
            var anhSP = _context.AnhSanPhams.Where(x => x.MaSP == maSP).ToList();
			var thongTinSP = _context.ThongTinChiTietSps.Where(x=> x.MaSP == maSP).ToList();
			var homeProductDetailViewModel = new HomeProductDetailViewModel
			{
				danhMucSanPham = sp,
				anhSp = anhSP,
                thongTinChiTietSp = thongTinSP
			};
            return View(homeProductDetailViewModel);
		}
        public IActionResult ProductCategory(string MaHangSX, int?page)
        {
            int pageSize = 16;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var lsSanPham = _context.DanhMucSanPhams.AsNoTracking().Where(x => x.MaHangSX == MaHangSX).OrderBy(x => x.TenSP);
            PagedList<DanhMucSanPham> lst = new PagedList<DanhMucSanPham>(lsSanPham, pageNumber, pageSize);
            ViewBag.MaHangSX = MaHangSX;
            return View(lst);
            
        }
        //[Authentication]
        public IActionResult Privacy()
		{
			return View();
		}

        //public IActionResult AddToCartMany(string maSP, int quantity)
        //{
        //    DanhMucSanPham? product = _context.DanhMucSanPhams.FirstOrDefault(p => p.MaSP == maSP);

        //    if (product != null)
        //    {
        //        Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
        //        Cart.AddItem(product, quantity);

        //        HttpContext.Session.SetJson("cart", Cart);
        //    }
        //    return View("ShopCart", Cart);
        //    //return RedirectToAction("ProductDetail", "Home");
        //    //return View("/Home/ProductDetail", Cart);
        //    //return Redirect("ShopCart");
        //}

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}