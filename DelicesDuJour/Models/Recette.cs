namespace DelicesDuJour.Models
{
    public class Recette
    {
        public int id { get; }
        public string? nom { get; set; }
        public int? temps_preparation { get; set; }
        public int? temps_cuisson { get; set; }
        public int difficulte { get; set; }
        public string photo { get; set; }

       
    }
}
