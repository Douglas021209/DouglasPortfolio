using DouglasPortfolio.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using DouglasPortfolio.Models;

namespace DouglasPortfolio.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
        public IActionResult Projects()
        {
            List<Project> projects = new List<Project>();

            projects.Add(new Project
            {
                Id = 1,
                Name = "Financial Advisor",
                Description = "A C++ application designed to help users make better financial decisions",
                Technology= "C++"
            });

            projects.Add(new Project
            {
                Id = 2,
                Name = "Campus Connect",
                Description = "A university team project developed to connect students and campus services.",
                Technology = "C#"
            });

            return View(projects);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
