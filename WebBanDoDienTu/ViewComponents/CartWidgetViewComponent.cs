using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Infrastructure;
using WebBanDoDienTu.Models;
using WebBanDoDienTu.Resposity;

namespace WebBanDoDienTu.ViewComponents
{
    public class CartWidgetViewComponent : ViewComponent
    {
        //private readonly WebDbContext _context;

        //public CartWidgetViewComponent(WebDbContext context)
        //{
        //    _context = context;
        //}

        public IViewComponentResult Invoke()
        {
            return View(HttpContext.Session.GetJson<Cart>("cart"));
        }
    }

    
}
