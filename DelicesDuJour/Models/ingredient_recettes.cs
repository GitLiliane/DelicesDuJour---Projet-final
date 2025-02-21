namespace DelicesDuJour.Models
{
    public class ingredient_recettes
    {
        public int id_ingredient { get; }
        public int id_recette { get; set; }
        public string? quantite { get; set; }
      
    }
}
