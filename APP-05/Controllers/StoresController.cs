using APP_05.Models;
using Microsoft.AspNetCore.Mvc;

namespace APP_05.Controllers
{
    public class StoresController : Controller
    {

        public IActionResult Index()
        {
            var Store = GetStore();
            return View(Store);
        }

        public IActionResult Default()
        {
            return View();
        }
        public IActionResult Order()
        {
            return View();
        }
        public IActionResult Menu()
        {
            return View();
        }

        public List<Store> GetStore()
        {
            var list = new List<Store>
            {
                new Store  { Id = 1, Name = "Samer Baker", Address = "Near Rehmat bakers Khuiratta" }
            };
            return list;
        }
    }
}
