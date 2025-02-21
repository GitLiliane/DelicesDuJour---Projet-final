using DelicesDuJour.Models;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Dapper;

namespace DelicesDuJour.Controllers
{
    public class RecettesController : Controller
    {
        // attribut stockant la chaîne de connexion à la base de données
        private readonly string _connexionString;

        /// <summary>
        /// Constructeur de LivresController
        /// </summary>
        /// <param name="configuration">configuration de l'application</param>
        /// <exception cref="Exception"></exception>
        public RecettesController(IConfiguration configuration)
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
    }
}
