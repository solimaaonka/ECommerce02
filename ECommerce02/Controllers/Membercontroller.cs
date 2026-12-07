using Microsoft.AspNetCore.Mvc;

namespace ECommerce02.Controllers
{
    public class Membercontroller : Controller
    {
        //public IActionResult Search(string ? term,string ?Name, int id)
        //public IActionResult Search(ProductFilter filter)
        public IActionResult Search(int id, int otherid)
        {
            return View();
        }
        public IActionResult Index()
        {
            //return RedirectToRoute("Member");
            return View();
            //return View(new Member());
            //return View(testc, new Member());
        }
        //[HttpGet("test/{id}")]
        //public IActionResult GetMemberById(int id)
        //{
        //    return View();
        //}

    }
}
