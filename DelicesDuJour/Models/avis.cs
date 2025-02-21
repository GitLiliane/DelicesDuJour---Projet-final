namespace DelicesDuJour.Models
{
    public class avis
    {
        public int id_recette { get; }
        public int? id_utilisateur { get; set; }
        public int? note { get; set; }
        public string? commentaire { get; set; }
       
    }
}
