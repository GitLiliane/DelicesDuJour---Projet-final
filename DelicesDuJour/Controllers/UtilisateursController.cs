using Dapper;
using DelicesDuJour.Models;
using Microsoft.AspNetCore.Mvc;
using Npgsql;


namespace DelicesDuJour.Controllers
{
    public class UtilisateursController : Controller
    {
        // attribut stockant la chaîne de connexion à la base de données
        private readonly string _connexionString;

        /// <summary>
        /// Constructeur de LivresController
        /// </summary>
        /// <param name="configuration">configuration de l'application</param>
        /// <exception cref="Exception"></exception>
        public UtilisateursController(IConfiguration configuration)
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
            string query = "Select * from utilisateurs";
            List<Utilisateur> utilisateurs;
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                utilisateurs = connexion.Query<Utilisateur>(query).ToList();
            }
            return View(utilisateurs);
        }

        public IActionResult Detail(int id)
        {
            string queryUtilisateur = "SELECT * FROM utilisateurs WHERE utilisateurs.id=@identifiant";
            Utilisateur utilisateur;
            
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                try
                {
                    utilisateur = connexion.QueryFirst<Utilisateur>(queryUtilisateur, new { identifiant = id });
                    
                }
                catch (Exception)
                {
                    return NotFound();
                }
            }

            return View(utilisateur);

        }
    }
    
}
