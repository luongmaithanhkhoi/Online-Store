using Microsoft.AspNetCore.Mvc;

namespace WebBanDoDienTu.Areas.Admin.Controllers
{
    public class ChartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
