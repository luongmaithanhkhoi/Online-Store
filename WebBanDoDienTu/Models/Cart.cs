using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebBanDoDienTu.Models
{
    public class Cart
    {
        public List<CartLine> Lines { get; set; } = new List<CartLine>();

        public void AddItem(DanhMucSanPham product, int quantity)
        {
           
            CartLine? line = Lines.Where(p => p.danhMucSanPham.MaSP == product.MaSP).FirstOrDefault();
            if (line == null)
            {
               
                Lines.Add(new CartLine
                {
                    danhMucSanPham = product,
                    Quantity = quantity
                });
               
            }
            else
            {
                
                line.Quantity += quantity;
                
            }
        }

        public void RemoveLine(DanhMucSanPham product) => Lines.RemoveAll(p=>p.danhMucSanPham.MaSP == product.MaSP);

        public decimal ComputeTotalValues() 
        {
            return (decimal)Lines.Sum(p => p.danhMucSanPham.GiaNhoNhat * p.Quantity);
        }
        
      
        public void Clear() => Lines.Clear();
    }
    public class CartLine
    {
        public int CartLineID { get; set; }
        public DanhMucSanPham danhMucSanPham { get; set; } = new();
        public int Quantity { get; set; }
    }
}
