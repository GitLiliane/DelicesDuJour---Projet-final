using Microsoft.AspNetCore.Mvc.Rendering;

namespace DelicesDuJour.Models
{
    public class EditeurRecetteViewModel
    {
        public Recette recette { get; set; }
        public List<SelectListItem> categories { get; set; } = new List<SelectListItem>();

        public Ingredient ingredient { get; set; }




    }
}
