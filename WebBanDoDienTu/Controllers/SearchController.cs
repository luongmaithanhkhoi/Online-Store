using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Models;
using WebBanDoDienTu.Models.ProductModels;
using X.PagedList;

namespace WebBanDoDienTu.Controllers
{
    public class SearchController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly WebDbContext _context;

        public SearchController(WebDbContext context, ILogger<HomeController> logger)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult GetInfo([FromBody] SearchData searchData)
        {
            List<DanhMucSanPham> ls = new List<DanhMucSanPham>();
            if( searchData.Search != null)
            {
                ls = _context.DanhMucSanPhams.AsNoTracking().Where(x=>x.TenSP.Contains(searchData.Search)).ToList();
                return PartialView("_ReturnProductSearchs", ls);
            }

            return Content("No San Pham");
        }
        //[HttpGet]
        //public ActionResult KqTimKiem(string searchKey, int?page)
        //{
        //    int pageSize = 4;
        //    int pageNumber = page == null || page < 0 ? 1 : page.Value;
        //    var lstSP = _context.DanhMucSanPhams.Where(n => n.TenSP.Contains(searchKey));
        //    PagedList<DanhMucSanPham> lst = new PagedList<DanhMucSanPham>(lstSP, pageNumber, pageSize);
        //    ViewBag.SearchKey = searchKey;
        //    return View(lst);
        //}

        //[HttpPost]
        //public ActionResult KqTimKiem(string searchKey, int? page, FormCollection f)
        //{
        //    int pageSize = 4;
        //    int pageNumber = page == null || page < 0 ? 1 : page.Value;
        //    var lstSP = _context.DanhMucSanPhams.Where(n => n.TenSP.Contains(searchKey));
        //    PagedList<DanhMucSanPham> lst = new PagedList<DanhMucSanPham>(lstSP, pageNumber, pageSize);
        //    ViewBag.SearchKey = searchKey;
        //    return View(lst);
        //}
    }
}
