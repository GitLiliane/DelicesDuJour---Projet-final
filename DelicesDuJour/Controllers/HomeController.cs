using Dapper;
using DelicesDuJour.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Diagnostics;


namespace DelicesDuJour.Controllers
{
    public class HomeController : Controller
    {

        // attribut stockant la chaîne de connexion à la base de données
        private readonly string _connexionString;

        /// <summary>
        /// Constructeur de LivresController
        /// </summary>
        /// <param name="configuration">configuration de l'application</param>
        /// <exception cref="Exception"></exception>
        private readonly ILogger<HomeController> _logger;

        public HomeController(IConfiguration configuration)
        {
            // récupération de la chaîne de connexion dans la configuration
            _connexionString = configuration.GetConnectionString("GestionRecettes")!;
            // si la chaîne de connexionn'a pas été trouvé => déclenche une exception => code http 500 retourné
            if (_connexionString == null)
            {
                throw new Exception("Error : Connexion string not found ! ");
            }
        }

        public IActionResult Index()
        {
            string query = "Select * from recettes";
            List<Recette> recettes;
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                recettes = connexion.Query<Recette>(query).ToList();
            }
            return View(recettes);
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

        [Route("/Home/HandleError/{statusCode}")]
        public IActionResult HandleError(int statusCode)
        {
            if (statusCode == 403)
            {
                return View("AccessDenied");
            }
            else if (statusCode == 404)
            {
                return View("NotFound");
            }
            else
            {
                return View("AutresErreurs");
            }
        }


    }
}
