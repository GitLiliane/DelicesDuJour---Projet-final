using Dapper;
using DelicesDuJour.Models;
using Microsoft.AspNetCore.Authorization;
using Npgsql;
using System.Security.Claims;

namespace DelicesDuJour.Authorization
{
    // This class contains logic for determining whether MinimumAgeRequirements in authorization
    // policies are satisfied or not
    internal class EstCreateurAuthorizationHandler : AuthorizationHandler<EstCreateurRequirement>
    {
        private readonly ILogger<EstCreateurAuthorizationHandler> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _connexionString;
        public EstCreateurAuthorizationHandler(IHttpContextAccessor httpContextAccessor, ILogger<EstCreateurAuthorizationHandler> logger, IConfiguration configuration)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            // récupération de la chaîne de connexion dans la configuration
            _connexionString = configuration.GetConnectionString("GestionRecettes")!;
            // si la chaîne de connexionn'a pas été trouvé => déclenche une exception => code http 500 retourné
            if (_connexionString == null)
            {
                throw new Exception("Error : Connexion string not found ! ");
            }
        }

        // Check whether a given MinimumAgeRequirement is satisfied or not for a particular context
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, EstCreateurRequirement requirement)
        {
            // Log as a warning so that it's very clear in sample output which authorization policies 
            // (and requirements/handlers) are in use
            _logger.LogWarning("Evaluating authorization requirement for createur ");


            // récupérer l'id de l'utilisateur
            string idUser = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            // récupérer le rôle de l'administrateur'
            string role = context.User.FindFirstValue(ClaimTypes.Role);

            int idRecette = int.Parse(_httpContextAccessor.HttpContext.Request.RouteValues["id"].ToString());

            // récupération createur recette
            int id_utilisateur;
            string query = "SELECT id_utilisateur FROM recettes where id=@id";
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                id_utilisateur = connexion.QuerySingle<int>(query, new { id = idRecette });
            }



            if (id_utilisateur != 0 && idUser != null && idUser.Length > 0)
            {


                // If the user meets the age criterion, mark the authorization requirement succeeded
                if (idUser == id_utilisateur.ToString() || role == "Admin")
                {
                    _logger.LogInformation("Createur authorization requirement createur satisfied");
                    context.Succeed(requirement);
                }
                //else
                //{
                //    _logger.LogInformation("Current user's DateOfBirth claim ({dateOfBirth}) does not satisfy the minimum age authorization requirement {age}",
                //        dateOfBirthClaim.Value,
                //        requirement.Age);
                //}
            }
            else
            {
                _logger.LogInformation("Vous ne pouvez pas modifier le livre, car vous n'êtes pas son créateur");
            }

            return Task.CompletedTask;
        }
    }
}
