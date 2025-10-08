using Microsoft.AspNetCore.Mvc;
using WebBanDoDienTu.Repository;
using WebBanDoDienTu.Resposity;

namespace WebBanDoDienTu.ViewComponents
{
    public class ProductCategoryViewComponent : ViewComponent
    {
        private readonly IProductCategoryRepository productCategoyRepository;

        
        public ProductCategoryViewComponent(IProductCategoryRepository lsp)
        {
            productCategoyRepository = lsp;
        }


        public async Task<IViewComponentResult> InvokeAsync()
        {
            var Sp = productCategoyRepository.GetAllProduct().OrderBy(x => x.MaHangSX);
            return View(Sp);
        }
    }
}
