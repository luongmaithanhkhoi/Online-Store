using Microsoft.AspNetCore.Mvc;
using WebBanDoDienTu.Resposity;

namespace WebBanDoDienTu.ViewComponents
{
    public class LoaiSpMenuSearchViewComponent : ViewComponent
    {
        private readonly ILoaiSpRepository _component;

        public LoaiSpMenuSearchViewComponent(ILoaiSpRepository lsp)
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
