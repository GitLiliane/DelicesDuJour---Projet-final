using Dapper;
using DelicesDuJour.Models;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Security.Claims;

namespace DelicesDuJour.Controllers
{
    public class MonCompteController : Controller
    {
        // attribut stockant la chaîne de connexion à la base de données
        private readonly string _connexionString;

        /// <summary>
        /// Constructeur de LivresController
        /// </summary>
        /// <param name="configuration">configuration de l'application</param>
        /// <exception cref="Exception"></exception>
        public MonCompteController(IConfiguration configuration)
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
            return View();
        }
        public IActionResult MesRecettes(int identifiant)
        {
            string queryMesRecettes = "SELECT * FROM recettes WHERE id_utilisateur=@identifiant";

            identifiant = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            List<Recette> recettes;
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                try
                {
                    recettes = connexion.Query<Recette>(queryMesRecettes, new { identifiant = identifiant }).ToList(); 
                   

                }
                catch (Exception)
                {
                    return NotFound();
                }
            }
            return View("MesRecettes", recettes);
        }
    }
}
