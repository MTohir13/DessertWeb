using DessertWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace DessertWeb.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Submit(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", contact);
            }

            StaticContactData.Add(contact);

            TempData["ContactSuccess"] =
                "Thank you for contacting us! Your message has been received.";

            return RedirectToAction("Thanks");
        }

        [HttpGet]
        public IActionResult Thanks()
        {
            return View();
        }
    }
}