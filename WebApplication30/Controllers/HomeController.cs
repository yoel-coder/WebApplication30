using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication30.Models;

namespace WebApplication30.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString= @"Data Source=.\sqlexpress;Initial Catalog=Carlist;Integrated Security=True;TrustServerCertificate=true;";
        public IActionResult Index()
        {
            //look
            var manager = new ManagerClass(_connectionString);
            var cvm = new CarsViewModel();
            cvm.Cars = manager.GetCars();
            return View(cvm);
        }

        public IActionResult Addcar()
        { 
            return View();
        }
        [HttpPost]
        public IActionResult Addcar(Car car)
        {
            var manager = new ManagerClass(_connectionString);
            manager.AddCar(car);
            return Redirect("/home/Index");
        }
        public IActionResult YearSort1()
        {
            var manager = new ManagerClass(_connectionString);
            var cvm = new CarsViewModel();
            cvm.Cars = manager.GetCars().OrderByDescending(c=>c.Year).ToList();
            return View(cvm);
        }

        public IActionResult YearSort2()
        {
            var manager = new ManagerClass(_connectionString);
            var cvm = new CarsViewModel();
            cvm.Cars = manager.GetCars().OrderBy(c => c.Year).ToList();
            return View(cvm);
        }
    }
}
