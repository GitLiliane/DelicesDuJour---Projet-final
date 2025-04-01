namespace DelicesDuJour.Models
{
    public class Avis
    {
        public int id_recette { get; set; }
        public int? id_utilisateur { get; set; }
        public int? note { get; set; }
        public string? commentaire { get; set; }

        public DateTime date_commentaire { get; set; }
        public Utilisateur utilisateur { get; set; }

       
    }
}
