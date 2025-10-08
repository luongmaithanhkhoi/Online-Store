using Microsoft.AspNetCore.Mvc;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Infrastructure;
using WebBanDoDienTu.Models;

namespace WebBanDoDienTu.Controllers
{
    public class CheckOutController : Controller
    {
        private readonly WebDbContext _context;
        public Cart? Cart { get; set; }
        public CheckOutController(WebDbContext context)
        {

            _context = context;
        }
        public IActionResult Index()
        {
            return View("CheckOut", HttpContext.Session.GetJson<Cart>("cart"));
            //return View();
        }


      
    }
}
