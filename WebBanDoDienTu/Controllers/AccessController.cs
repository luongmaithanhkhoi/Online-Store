using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Models;
using System.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using WebBanDoDienTu.Models.Authentication;

namespace WebBanDoDienTu.Controllers
{
    public class AccessController : Controller
    {
        private readonly WebDbContext _context;

        public AccessController(WebDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Login()
        {
            if(HttpContext.Session.GetString("UserName") == null && HttpContext.Session.GetString("Admin") == null)
            {
                return View();
            }
            else if(HttpContext.Session.GetString("UserName") != null )
            {
                return RedirectToAction("Index", "Home");
            } else if (HttpContext.Session.GetString("Admin") != null )
            {
                return Redirect("/admin/homeadmin");
            }
            return Ok();
         
        }

        [HttpPost]
        public IActionResult Login(NguoiDung user) 
        {
            if(HttpContext.Session.GetString("UserName")==null)
            {
                var u = _context.NguoiDungs.Where(x=>x.UserName.Equals(user.UserName)
                 && x.Password.Equals(user.Password)).FirstOrDefault();
                if (u != null)
                {
                    if(u.LoaiUser == 0)
                    {
                        HttpContext.Session.SetString("UserName", u.UserName.ToString());
                        return RedirectToAction("Index", "Home");
                    }
                    if(u.LoaiUser == 1)
                    {
                        HttpContext.Session.SetString("Admin", u.UserName.ToString());
                      
                        return Redirect("/admin/homeadmin");
                    }
                    
                } 

              
            }
            ViewBag.error = "Tài Khoản Không Đúng";
            return View();
           
        }
        public IActionResult Logout()
        {
            
            HttpContext.Session.Clear();
            HttpContext.Session.Remove("UserName");
            HttpContext.Session.Remove("Admin");
            return RedirectToAction("Index", "Home");
        }
        //[HttpPost]
        public IActionResult Register()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Register(NguoiDung ng)
        {

            var ktUser = _context.NguoiDungs.Where(x=>x.UserName.Equals(ng.UserName)).FirstOrDefault(); 
            if(ktUser != null)
            {
                ViewBag.error = "Tên tài khoản đã tồn tại";
                return View();
            } else
            {
                ng.LoaiUser = 0;
                _context.NguoiDungs.Add(ng);
                _context.SaveChanges();
                ViewBag.success = "Tạo tài khoản thành công. Mời bạn đến trang đăng nhập";
                return Redirect("/Access/Login");

            }
        }
        [Authentication]
        public IActionResult ChangePassword()
        {
            var user = HttpContext.Session.GetString("UserName");
            
            var us = _context.NguoiDungs.Find(user);
            return View(us);
            
        }
        [Authentication]
        [HttpPost]
      
        public IActionResult ChangePassword(NguoiDung us)
        {
            us.LoaiUser = 0;
            _context.Entry(us).State = EntityState.Modified;
            _context.SaveChanges();
            Logout();
            return Redirect("/Access/Login");
        }
    }
}
