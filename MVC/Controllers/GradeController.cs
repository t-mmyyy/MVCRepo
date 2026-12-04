using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Controllers
{
    public class GradeController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(GradeModel model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Success", model);
            }

            return View(model);
        }

        public IActionResult Success(GradeModel model)
        {
            return View(model);
        }
    }
}