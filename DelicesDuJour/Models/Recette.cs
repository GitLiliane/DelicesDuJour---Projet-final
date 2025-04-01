using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DelicesDuJour.Models
{
    public class Recette
    {
        public int id { get; set; }
        [DisplayName("Nom")]
        public string? nom { get; set; }
        [DisplayName("Temps de préparation")]
        [DataType(DataType.Time)]
        public TimeSpan? temps_preparation { get; set; }
        [DisplayName("Temps de cuisson")]
        [DataType(DataType.Time)]
        public TimeSpan? temps_cuisson { get; set; }
        [DisplayName("Difficulté")]
        [Range(1,3)]    
        public int difficulte { get; set; }
               
        public List<Etape>? etapes { get; set; } = new List<Etape>();

        public List<Ingredient>? ingredients { get; set; } = new List<Ingredient>();
        public List<Avis>? avis { get; set; } = new List<Avis>();
        public List<Categorie> categories { get; set; } = new List<Categorie>(); // utilisé pour l'affichage

        [DisplayName("Catégories")]
        public List<int> categories_ids { get; set; } = new List<int>(); // utilisé pour la création ou l'édition

        public string? photo { get; set; } // pour l'affichage

        public IFormFile photoFile { get; set; } // pour le formulaire

        
        public int? id_utilisateur { get; set; }

       

    }
}
