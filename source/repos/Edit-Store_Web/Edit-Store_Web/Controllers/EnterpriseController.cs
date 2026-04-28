using System.Collections.Generic;
using System.Web.Mvc;
using Edit_Store_Web.Models;

namespace Edit_Store_Web.Controllers
{
    public class EnterpriseController : Controller
    {
        public ActionResult Index()
        {
            var model = new EnterpriseViewModel
            {
                EnterpriseName = "Enterprise Name",
                ProfileImage = "/Content/images/profile.png",
                BannerImage = "/Content/images/banner.jpg",

                Products = new List<ProductViewModel>
                {
                    new ProductViewModel
                    {
                        Id = 1,
                        StoreName = "Store Name",
                        ProductName = "Bento Meal",
                        Description = "Rice, viand, and side dish.",
                        Price = 75,
                        ImageUrl = "/Content/images/product1.jpg"
                    },
                    new ProductViewModel
                    {
                        Id = 2,
                        StoreName = "Store Name",
                        ProductName = "Bento Meal",
                        Description = "Fresh daily meal.",
                        Price = 75,
                        ImageUrl = "/Content/images/product2.jpg"
                    },
                    new ProductViewModel
                    {
                        Id = 3,
                        StoreName = "Store Name",
                        ProductName = "Bento Meal",
                        Description = "Best seller.",
                        Price = 75,
                        ImageUrl = "/Content/images/product3.jpg"
                    },
                    new ProductViewModel
                    {
                        Id = 4,
                        StoreName = "Store Name",
                        ProductName = "Bento Meal",
                        Description = "Tasty and affordable.",
                        Price = 75,
                        ImageUrl = "/Content/images/product4.jpg"
                    }
                }
            };

            return View(model);
        }
    }
}