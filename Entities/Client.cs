using System;
 
namespace locationvoituree .Entities
{
    public class Client
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string CIN { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Adresse { get; set; }
        public DateTime DateNaissance { get; set; }
        public string NumeroPermis { get; set; }

        public string NomComplet
        {
            get { return $"{Prenom} {Nom}"; }
        }

        public override string ToString()
        {
            return $"{NomComplet} - CIN: {CIN}";
        }
    }
}