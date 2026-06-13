using System;

namespace locationvoituree.Entities
{
    public class Location
    {
        public int Id { get; set; }
        public int IdVoiture { get; set; }
        public int IdClient { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal PrixTotal { get; set; }
        public string Statut { get; set; }
        public string Remarques { get; set; }

        // Propriétés pour affichage
        public string NomClient { get; set; }
        public string MatriculeVoiture { get; set; }
        public string MarqueModele { get; set; }

        public Location()
        {
            DateDebut = DateTime.Now;
            DateFin = DateTime.Now.AddDays(1);
            Statut = "En cours";
        }

        public int NombreJours
        {
            get { return (DateFin - DateDebut).Days + 1; }
        }

        public override string ToString()
        {
            return $"Location #{Id} - {NomClient} - {MarqueModele}";
        }
    }
}