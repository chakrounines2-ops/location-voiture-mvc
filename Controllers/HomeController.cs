using LocationVoitures.Web.Models;
using LocationVoitures.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LocationVoitures.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IVoitureRepository _voitureRepository;

        // Injection du repository des voitures par constructeur
        public HomeController(IVoitureRepository voitureRepository)
        {
            _voitureRepository = voitureRepository;
        }

        // Page d'accueil : catalogue dynamique des véhicules
        public IActionResult Index()
        {
            var voitures = _voitureRepository.GetAll();
            return View(voitures);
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
