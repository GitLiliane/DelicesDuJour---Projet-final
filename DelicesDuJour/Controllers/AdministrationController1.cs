using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DelicesDuJour.Models;
using Npgsql;
using Dapper;

namespace DelicesDuJour.Controllers;

[Authorize(Roles = "Admin")]
public class AdministrationController : Controller
{
    // attribut stockant la chaîne de connexion à la base de données
    private readonly string _connexionString;

    /// <summary>
    /// Constructeur de LivresController
    /// </summary>
    /// <param name="configuration">configuration de l'application</param>
    /// <exception cref="Exception"></exception>
    public AdministrationController(IConfiguration configuration)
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

    public IActionResult TousRecettes()
    {
        string query = "Select * from recettes";
        List<Recette> recettes;
        using (var connexion = new NpgsqlConnection(_connexionString))
        {
            recettes = connexion.Query<Recette>(query).ToList();
        }

        return View(recettes);
    }

    public IActionResult TousUtilisateurs()
    {
        string query = "Select * from utilisateurs";
        List<Utilisateur> utilisateurs;
        using (var connexion = new NpgsqlConnection(_connexionString))
        {
            utilisateurs = connexion.Query<Utilisateur>(query).ToList();
        }

        return View(utilisateurs);
    }
}