using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;

namespace DelicesDuJour.Models
{
    public class RechAvanceeViewModel
    {

        #region FormulairePost

        [DisplayName("Rechercher")]
        public string nom { get; set; }
        [DisplayName("Catégories")]
        public List<int> categories_id { get; set; }

        public int difficulte { get; set; }
        #endregion

        //public Avis avis { get; set; }

        //public Ingredient ingredient { get; set; }
        #region FormulaireGet
        [DisplayName("Catégories")]
        public List<SelectListItem>? categories { get; set; } = new List<SelectListItem>();
        #endregion
        public List<Recette> recette { get; set; }



    }
}
