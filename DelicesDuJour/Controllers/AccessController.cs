using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Dapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using BC = BCrypt.Net.BCrypt;

using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using DelicesDuJour.Models;
using Microsoft.AspNetCore.Identity;

namespace DelicesDuJour.Controllers;

public class AccessController : Controller
{

    private readonly string _connexionString;

    public AccessController(ILogger<HomeController> logger, IConfiguration configuration)
    {
        // récupération de la chaîne de connexion dans la configuration
        _connexionString = configuration.GetConnectionString("GestionRecettes")!;
        // si la chaîne de connexionn'a pas été trouvé => déclenche une exception => code http 500 retourné
        if (_connexionString == null)
        {
            throw new Exception("Error : Connexion string not found ! ");
        }
    }

    /// <summary>
    /// Retourne le forulaire d'inscription et de connexion
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public IActionResult SignUp()
    {
        return View();
    }

    [HttpPost]
    public IActionResult SignUp([FromForm] Utilisateur utilisateur)
    {
        string query = "SELECT * FROM Utilisateurs WHERE email = @email";
        using (var connexion = new NpgsqlConnection(_connexionString))
        {
            List<Utilisateur> utilisateursDB = connexion.Query<Utilisateur>(query, new { Email = utilisateur.email }).ToList();

            if (utilisateursDB.Count > 0)
            {
                ViewData["ValidateMessage"] = "email already used";
                return View();
            }
            else
            {
                string insertQuery = "INSERT INTO Utilisateurs (identifiant,email,pass_word,role_id) VALUES (@identifiant,@email,@password,2)";

                string HashedPassword = BC.HashPassword(utilisateur.pass_word);

                int RowsAffected = connexion.Execute(insertQuery, new { identifiant = utilisateur.identifiant,  email = utilisateur.email, password = HashedPassword });
                if (RowsAffected == 1)
                {
                    TempData["ValidateMessage"] = "Your subscribtion is done. Please log in with your credentials.";
                    return RedirectToAction("SignIn");

                }
                else
                {
                    ViewData["ValidateMessage"] = "Error during the signin process, please try again.";
                    return View();
                }
            }
        }
    }

    [HttpGet]
    public IActionResult SignIn()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SignIn([FromForm] Utilisateur utilisateur)
    {
        
        ModelState["email"]!.ValidationState = ModelValidationState.Valid;
        

        if (!ModelState.IsValid) // Si le modèle est invalide, on affiche un message d’erreur et on renvoie l’utilisateur à la vue de connexion
        {
            ViewData["ValidateMessage"] = "Email ou mot de passe invalide.";
            return View();
        }
        string query = "SELECT utilisateurs.id, email, utilisateurs.identifiant, pass_word, roles.id, roles.nom FROM Utilisateurs JOIN Roles ON utilisateurs.role_id = roles.id WHERE email = @email";
        // Cette requête SQL permet de récupérer les infos de l’utilisateur en fonction de son e-mail, y compris son rôle

        using (var connexion = new NpgsqlConnection(_connexionString)) //  Connexion à la base de données PostgreSQL, via la chaîne de connexion privée _connexionString
        {
            Utilisateur utilisateurDB;
            try
            {
                utilisateurDB = connexion.Query<Utilisateur, Role, Utilisateur>(query, (utilisateur, role) => {
                    utilisateur.role = role;
                    return utilisateur; // on exécute la requête SQL avec Dapper. on mappe les résultats sur les deux objets Utilisateur et Role
                },
                 new { Email = utilisateur.email }
                 , splitOn: "id").First(); // Dapper sait où séparer les résultats pour créer les deux objets
            }
            catch (InvalidOperationException)
            {
                Response.StatusCode = 403; // Si aucun utilisateur n’est trouvé avec l’e-mail donné, une exception est levée, et on renvoie un message d’erreur avec un code HTTP 403
                ViewData["ValidateMessage"] = "Wrong email or password.";
                return View();
            }

            if (BC.Verify(utilisateur.pass_word, utilisateurDB.pass_word))
            {
                List<Claim> claims = new List<Claim>()
                     {
                         new Claim(ClaimTypes.Email, utilisateur.email),
                         new Claim(ClaimTypes.NameIdentifier, utilisateurDB.id.ToString()),
                         
                         new Claim(ClaimTypes.Role,utilisateurDB.role.nom)
                     };

                ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                AuthenticationProperties properties = new AuthenticationProperties()
                {
                    AllowRefresh = true // A partir de cette nouvelle authentification, l’utilisateur peut rafraîchir sa session. 
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), properties);

                if (Request.Form.ContainsKey("ReturnURL")) // Si une URL de retour est présente, on y redirige l’utilisateur, sinon on le redirige vers la page d’accueil. Et si le mot de passe est incorrect, on le redirige vers la vue avec un message d’erreur. 
                {
                    return Redirect(Request.Form["ReturnURL"]!);
                }
                return RedirectToAction("Index", "Home");
            }
            else
            {
                Response.StatusCode = 403;
                ViewData["ValidateMessage"] = "Wrong email or password.";
                return View();
            }

        }
    }

    [Authorize]
    public async Task<IActionResult> LogOut()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("SignIn", "Access");
    }
}

