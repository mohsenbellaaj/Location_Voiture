using System;

namespace locationvoituree.Entities
{
    public class Voiture
    {
        public int Id { get; set; }
        public string Matricule { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public int Annee { get; set; }
        public decimal PrixParJour { get; set; }
        public bool Disponible { get; set; }
        public string Couleur { get; set; }
        public int Kilometrage { get; set; }

        public Voiture()
        {
            Disponible = true;
        }

        public override string ToString()
        {
            return $"{Marque} {Modele} ({Matricule}) - {PrixParJour:F2} DT/jour";
        }
    }
}