using DelicesDuJour.Models;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Dapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using DelicesDuJour.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.ModelBinding;


namespace DelicesDuJour.Controllers
{
    [Authorize]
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
        [AllowAnonymous]
        public IActionResult Index(string categorie)
        {
            if (categorie == null)
            {
                string query = "Select * from recettes";
                List<Recette> recettes;
                using (var connexion = new NpgsqlConnection(_connexionString))
                {
                    recettes = connexion.Query<Recette>(query).ToList();
                }
                return View(recettes);
            }

            else if (categorie == "entrees")
            {
                string queryEntree = "Select recettes.* from categories_recettes \r\ninner join recettes on id_recette = recettes.id \r\ninner join categories on categories.id = id_categorie where lower(categories.nom) = 'entrée'";
                List<Recette> recettes;
                using (var connexion = new NpgsqlConnection(_connexionString))
                {
                    recettes = connexion.Query<Recette>(queryEntree).ToList();
                }
                return View(recettes);

            }

            else if (categorie == "plat")
            {
                string queryEntree = "Select recettes.* from categories_recettes \r\ninner join recettes on id_recette = recettes.id \r\ninner join categories on categories.id = id_categorie where lower(categories.nom) = 'plat'";
                List<Recette> recettes;
                using (var connexion = new NpgsqlConnection(_connexionString))
                {
                    recettes = connexion.Query<Recette>(queryEntree).ToList();
                }
                return View(recettes);
            }

            else if (categorie == "dessert")
            {
                string queryEntree = "Select recettes.* from categories_recettes \r\ninner join recettes on id_recette = recettes.id \r\ninner join categories on categories.id = id_categorie where lower(categories.nom) = 'dessert'";
                List<Recette> recettes;
                using (var connexion = new NpgsqlConnection(_connexionString))
                {
                    recettes = connexion.Query<Recette>(queryEntree).ToList();
                }
                return View(recettes);
            }

            else if (categorie == "soupe")
            {
                string queryEntree = "Select recettes.* from categories_recettes \r\ninner join recettes on id_recette = recettes.id \r\ninner join categories on categories.id = id_categorie where lower(categories.nom) = 'soupe'";
                List<Recette> recettes;
                using (var connexion = new NpgsqlConnection(_connexionString))
                {
                    recettes = connexion.Query<Recette>(queryEntree).ToList();
                }
                return View(recettes);
            }


            return View();
        }


        [AllowAnonymous]
        public IActionResult PageRecherche()
        {

            return View("Recherche");
        }

        [AllowAnonymous]
        public IActionResult Recherche(string recherche)
        {


            string queryRecette = "SELECT distinct recettes.nom,recettes.photo, recettes.id FROM Recettes inner join Ingredients_recettes\r\non ingredients_recettes.id_recette = recettes.id\r\ninner join ingredients on ingredients.id = ingredients_recettes.id_ingredient\r\nwhere lower(recettes.nom) like @recherche or lower(ingredients.nom) like @recherche";

            List<Recette> recettes;


            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                try
                {
                    recettes = connexion.Query<Recette>(queryRecette, new { recherche = $"%{recherche.ToLower()}%" }).ToList();

                }
                catch (Exception)
                {
                    return NotFound();
                }
            }

            return Json(recettes);
        }


        public IActionResult Detail(int id)
        {
            string queryRecette = "SELECT * FROM recettes WHERE recettes.id=@identifiant";
            string queryEtapes = "SELECT * FROM etapes WHERE id_recette=@identifiant";
            string queryIngredients = "SELECT * FROM ingredients_recettes inner join ingredients on id = id_ingredient WHERE id_recette=@identifiant";
            string query = "SELECT * FROM avis inner join utilisateurs on id_recette = id WHERE id_recette=@identifiant";
            DetailViewModel viewModel = new DetailViewModel();
            Recette recette;
            List<Avis> avis = new List<Avis>();
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                try
                {
                    recette = connexion.QueryFirst<Recette>(queryRecette, new { identifiant = id });
                    recette.etapes = connexion.Query<Etape>(queryEtapes, new { identifiant = id }).ToList();
                    recette.ingredients = connexion.Query<Ingredient>(queryIngredients, new { identifiant = id }).ToList();
                    recette.avis = connexion.Query<Avis, Utilisateur, Avis>(query, (avis, utilisateur) =>
                    {
                        avis.utilisateur = utilisateur;
                        return avis;
                    },
                    new { identifiant = id },
                    splitOn: "id").ToList();

                }
                catch (Exception)
                {
                    return NotFound();
                }
            }
            viewModel.recette = recette;

            return View(viewModel);

        }

        private List<SelectListItem> ConstruireListeCategories()
        {
            // récupération de toutes les catégories
            string queryCategories = "SELECT * FROM Categories";
            List<Categorie> categories;
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                categories = connexion.Query<Categorie>(queryCategories).ToList();
            }
            List<SelectListItem> liste_cat = new List<SelectListItem>();
            foreach (Categorie categorie in categories)
            {
                liste_cat.Add(new SelectListItem(categorie.nom, categorie.id.ToString()));
            }
            return liste_cat;
        }

        // Formulaire permettent de créer un livre
        [HttpGet]

        public IActionResult Nouveau()
        {
            EditeurRecetteViewModel viewModel = new EditeurRecetteViewModel();

            viewModel.categories = ConstruireListeCategories();

            ViewData["TitrePage"] = "Ajouter une nouvelle recette";
            ViewData["ActionFormulaire"] = "Nouveau";

            // retourne la vue spécifiée (qui est dans le dossier Livres)
            return View("EditeurRecette", viewModel);
        }


        [HttpPost]
        public IActionResult Nouveau([FromForm] Recette recette)
        {
            // pour accéder à l'utilisateur connecté :
            Console.Write(User.Identity.Name);
            string? filePath = null;
            try
            {


                ModelState["recette.id"].ValidationState = ModelValidationState.Skipped;
                if (!ModelState.IsValid)
                {
                    // TODO renvoyer la list de selectlistitem
                    // if (ModelState["livre.titre"].ValidationState == ModelValidationState.Invalid)
                    // {
                    //     ViewData["ValidateMessage"] = "Le titre n'est pas valide.";
                    // }
                    // ça va pas => on déclenche une exeption
                    throw new Exception("Le modèle n'est pas valide");

                }
                string query = "INSERT INTO Recettes (nom,temps_preparation,temps_cuisson,difficulte,photo,id_utilisateur) VALUES(@nom,@temps_preparation,@temps_cuisson,@difficulte,@photo,@id_utilisateur) RETURNING id;";
                string queryRecetteCategorie = "INSERT INTO categories_recettes(id_recette,id_categorie) VALUES(@id_recette,@id_categorie)";

                //  gestion de l'image'

                if (recette.photoFile != null && recette.photoFile.Length > 0)
                {
                    filePath = Path.Combine("/images/recettes/",
                        Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + Path.GetExtension(recette.photoFile.FileName)).ToString();

                    using (var stream = System.IO.File.Create("wwwroot" + filePath))
                    {
                        recette.photoFile.CopyTo(stream);
                    }
                    recette.photo = filePath;
                }

                using (var connexion = new NpgsqlConnection(_connexionString))
                {
                    connexion.Open();
                    using (var transaction = connexion.BeginTransaction())
                    {
                        recette.id_utilisateur = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                        // insert du livre et récupération de son id
                        int recette_id = connexion.ExecuteScalar<int>(query, recette);
                        if (recette_id == 0)
                        {
                            transaction.Rollback();
                            throw new Exception("Erreur pendant la création de la recette.");
                        }
                        else
                        {
                            // ajouter les liens avec les catégories
                            List<object> list = new List<object>();
                            foreach (int categorie_id in recette.categories_ids)
                            {
                                list.Add(new { id_recette = recette_id, id_categorie = categorie_id });
                            }
                            int res = connexion.Execute(queryRecetteCategorie, list);
                            if (res != recette.categories_ids.Count)
                            {
                                transaction.Rollback();
                                throw new Exception("Erreur pendant l'ajout des catégories");
                            }
                            transaction.Commit();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                if (filePath != null)
                {
                    System.IO.File.Delete("wwwroot" + filePath);
                }
                ViewData["ValidateMessage"] = e.Message;
                EditeurRecetteViewModel viewModel = new EditeurRecetteViewModel();
                viewModel.recette = recette;
                viewModel.categories = ConstruireListeCategories();
                return View("EditeurRecette", viewModel);
            }
            TempData["ValidateMessage"] = "La recette a bien été créé";
            return RedirectToAction("Index");
        }
        //[Authorize(Roles = "Admin")]
        [HttpGet]
        [EstCreateurAuthorize]
        public IActionResult Modifier(int id)
        {

            EditeurRecetteViewModel viewModel = new EditeurRecetteViewModel();

            viewModel.categories = ConstruireListeCategories();

            string queryRecette = $"SELECT * FROM Recettes WHERE recettes.id=@identifiant";
            string queryCategories = "SELECT id_categorie FROM categories_recettes WHERE id_recette=@identifiant";


            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                try
                {
                    viewModel.recette = connexion.QueryFirst<Recette>(queryRecette, new { identifiant = id });
                    viewModel.recette.categories_ids = connexion.Query<int>(queryCategories, new { identifiant = id }).ToList();
                }
                catch (Exception)
                {
                    return NotFound();
                }
            }
            ViewData["TitrePage"] = "Modification recette";
            ViewData["ActionFormulaire"] = "Modifier";

            if (viewModel.recette.photo != null)
            {
                ViewData["AfficherPhoto"] = true;
            }
            else
            {
                ViewData["AfficherPhoto"] = false;
            }


            // retourne la vue spécifiée (qui est dans le dossier Livres)
            return View("EditeurRecette", viewModel);
        }

        [HttpPost]
        [EstCreateurAuthorize]
        public IActionResult Modifier([FromForm] Recette recette)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    throw new Exception("Le modèle est pas valide");
                }
                string query = "UPDATE recettes SET nom=@nom, temps_preparation=@temps_preparation, temps_cuisson=@temps_cuisson, difficulte=@difficulte WHERE id=@id;";


                using (var connexion = new NpgsqlConnection(_connexionString))
                {
                    connexion.Open();
                    using (var transaction = connexion.BeginTransaction())
                    {
                        // mise à jour de la recette sans prendre en compte les catgéories
                        int res = connexion.Execute(query, recette);
                        if (res != 1)
                        {
                            transaction.Rollback();
                            throw new Exception("Erreur pendant la mise à jour de la recette");
                        }
                        else
                        {
                            // mise à jour des catégories
                            // 1 - suppression des catégories
                            string queryDelete = "DELETE FROM categories_recettes WHERE id_recette=@identifiant";
                            connexion.Execute(queryDelete, new { identifiant = recette.id });
                            // 2 - insertion des catégories
                            string queryRecetteCategorie = "INSERT INTO categories_recettes(id_recette,id_categorie) VALUES(@id_recette,@id_categorie)";
                            List<object> list = new List<object>();
                            foreach (int categorie_id in recette.categories_ids)
                            {
                                list.Add(new { id_recette = recette.id, id_categorie = categorie_id });
                            }
                            res = connexion.Execute(queryRecetteCategorie, list);
                            if (res != recette.categories_ids.Count)
                            {
                                transaction.Rollback();
                                throw new Exception("Erreur pendant l'ajout des catégories");
                            }


                            // On efface la couverture du livre
                            string? filePath = null;
                            string? photoAncienne = null;

                            if (recette.photoFile != null && recette.photoFile.Length > 0)
                            {
                                // récupération de l'ancienne couverture dans la BDD


                                string queryAnciennephoto = "SELECT photo FROM recettes WHERE id=@identifiant;";
                                photoAncienne = connexion.QueryFirst<string>(queryAnciennephoto, new { identifiant = recette.id });



                                // Création du chemin de la couverture
                                filePath = Path.Combine("/images/recettes/",
                                    Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + Path.GetExtension(recette.photoFile.FileName)).ToString();

                                using (var stream = System.IO.File.Create("wwwroot" + filePath))
                                {
                                    recette.photoFile.CopyTo(stream);
                                }
                                recette.photo = filePath;

                                string queryUpdatePhoto = "UPDATE recettes SET photo=@photo WHERE id=@identifiant;";
                                res = connexion.Execute(queryUpdatePhoto, new { photo = recette.photo, identifiant = recette.id });
                                if (res != 1)
                                {
                                    transaction.Rollback();
                                    throw new Exception("Problème pendant la mise à jour de la photo.");
                                }
                            }


                            transaction.Commit();

                            // On suprime l'image dans le fichier racine

                            if (photoAncienne != null && System.IO.File.Exists("wwwroot" + photoAncienne))
                            {
                                System.IO.File.Delete("wwwroot" + photoAncienne);
                            }



                        }

                    }
                }
                // TODO message de modification bien effectuée
                return RedirectToAction("Index");
            }
            catch (System.Exception e)
            {
                EditeurRecetteViewModel viewModel = new EditeurRecetteViewModel();
                // TODO gérer le renvoie vers le formulaire
                ViewData["TitrePage"] = "Modification recette";
                ViewData["ActionFormulaire"] = "Modifier";
                return View("EditeurRecette", viewModel);

            }


        }




        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult Avis([FromForm] Avis avis)
        {
            avis.id_utilisateur = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            string query = "INSERT INTO Avis(id_recette, id_utilisateur, note, commentaire, date_commentaire) VALUES(@id_recette, @id_utilisateur, @note, @commentaire, now())";



            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                try
                {
                    int res = connexion.Execute(query, avis);

                    if (res != 1)
                    {
                        throw new Exception("Erreur pendant l'ajout du commentaire, veuillez réessayer");

                    }

                }
                catch (Exception e)
                {
                    TempData["ValidateMessage"] = e.Message;
                    return RedirectToAction("Detail", new { id = avis.id_recette });
                }
            }

            TempData["ValidateMessage"] = "Votre avis a bien été ajouté";
            return RedirectToAction("Detail", new { id = avis.id_recette });

        }

        [HttpGet]

        public IActionResult RechAvancee()
        {
            RechAvanceeViewModel viewModel = new RechAvanceeViewModel();

            viewModel.categories = ConstruireListeCategories();

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult RechAvancee([FromForm] RechAvanceeViewModel viewModel)
        {

            string queryRecette = "" +
                "SELECT distinct recettes.nom,recettes.photo, recettes.id, recettes.difficulte " +
                "FROM Recettes " +
                "inner join Ingredients_recettes on ingredients_recettes.id_recette = recettes.id " +
                "\r\ninner join ingredients on ingredients.id = ingredients_recettes.id_ingredient " +
                "inner join categories_recettes on recettes.id = categories_recettes.id_recette " +
                "inner join categories on categories_recettes.id_categorie = categories.id" +
                "\r\nwhere (lower(recettes.nom) like @nom or lower(ingredients.nom) like @nom) " +
                "and (categories.id = @categorie)" + " and  (recettes.difficulte = @difficulte)";

            List<Recette> recettes = new List<Recette>();


            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                try
                {
                    foreach (int categorie_id in viewModel.categories_id)
                    {
                        recettes.AddRange(connexion.Query<Recette>(queryRecette, new { nom = $"%{viewModel.nom.ToLower()}%", categorie = categorie_id, difficulte = viewModel.difficulte }).ToList());
                    //viewModel.difficulte = connexion.Query<>(querydifficulte, new {});
                    }
                }
                catch (Exception)
                {
                    return NotFound();
                }
            }
            viewModel.recette = recettes;

            return View(viewModel);
        }
    }
}
