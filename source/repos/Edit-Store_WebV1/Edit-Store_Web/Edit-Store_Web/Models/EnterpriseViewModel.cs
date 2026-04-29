using System.Collections.Generic;

namespace Edit_Store_Web.Models
{
    public class EnterpriseViewModel
    {
        public string EnterpriseName { get; set; }
        public string ProfileImage { get; set; }
        public string BannerImage { get; set; }

        public List<ProductViewModel> Products { get; set; }
    }

    public class ProductViewModel
    {
        public int Id { get; set; }
        public string StoreName { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
    }
}