using WebBanDoDienTu.Models;
using Microsoft.AspNetCore.Mvc;
using WebBanDoDienTu.Resposity;
using Microsoft.AspNetCore.Mvc.ViewComponents;

namespace WebBanDoDienTu.ViewComponents
{
    public class LoaiSpMenuViewComponent : ViewComponent
    {
        private readonly ILoaiSpRepository _component;

        public LoaiSpMenuViewComponent(ILoaiSpRepository lsp)
        {
            _component = lsp;
        }

       
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var loaiSp = _component.GetAllLoaiSp().OrderBy(x => x.LoaiSp);
            return View(loaiSp);
        }

    }
}
