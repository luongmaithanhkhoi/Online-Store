using Microsoft.AspNetCore.Mvc;
using WebBanDoDienTu.Data;
using Microsoft.AspNetCore.Http;
using WebBanDoDienTu.Models;
using WebBanDoDienTu.Infrastructure;
using Microsoft.AspNetCore.Session;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Specialized;
using System.Web;
using WebBanDoDienTu.ViewModels;
using Microsoft.EntityFrameworkCore;
using X.PagedList;

namespace WebBanDoDienTu.Controllers
{
    //[Area("shopcart")]
    //[Route("shopcart")]
    //[Route("shopcart/home")]
    public class ShopCartController : Controller
    {
        public Cart? Cart { get; set; }

        private readonly WebDbContext _context;

        public ShopCartController(WebDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            
            return View("ShopCart", HttpContext.Session.GetJson<Cart>("cart"));
        }

        public IActionResult AddToCart(string maSP)
        {
            DanhMucSanPham? product = _context.DanhMucSanPhams.FirstOrDefault(p => p.MaSP == maSP);

            if (product != null)
            {
                Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
                Cart.AddItem(product, 1);
                
                HttpContext.Session.SetJson("cart", Cart);
            }
            return View("ShopCart", Cart);
            //return RedirectToAction("ProductDetail", "Home");
            //return View("/Home/ProductDetail", Cart);
            //return Redirect("ShopCart");
        }

        public IActionResult UpdateToCart(string maSP)
        {
            DanhMucSanPham? product = _context.DanhMucSanPhams.FirstOrDefault(p => p.MaSP == maSP);

            if (product != null)
            {
                Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
                Cart.AddItem(product, -1);

                HttpContext.Session.SetJson("cart", Cart);
            }
            return View("ShopCart", Cart);
        }

        public IActionResult RemoveFromCart(string maSP)
        {
            DanhMucSanPham? product = _context.DanhMucSanPhams.FirstOrDefault(p => p.MaSP == maSP);

            if (product != null)
            {
                Cart = HttpContext.Session.GetJson<Cart>("cart");
                Cart.RemoveLine(product);
                HttpContext.Session.SetJson("cart", Cart);

            }
            return View("ShopCart", Cart);
        }

        public IActionResult CheckOut()
        {
            return View("CheckOut", HttpContext.Session.GetJson<Cart>("cart"));
            //return View("CheckOuts");
        }

    }
}
