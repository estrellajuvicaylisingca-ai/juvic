using System.Web.Mvc;

namespace Edit_Store_Web.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Enterprise");
        }
    }
}
