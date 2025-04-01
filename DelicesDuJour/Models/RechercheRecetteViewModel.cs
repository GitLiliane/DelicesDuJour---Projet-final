using Microsoft.AspNetCore.Mvc.Rendering;

namespace DelicesDuJour.Models
{
    public class RechercheRecetteViewModel
    {
        public Recette Recette { get; set; }
        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }
}
