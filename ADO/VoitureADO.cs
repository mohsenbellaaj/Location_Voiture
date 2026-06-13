using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using locationvoituree.Entities;

namespace locationvoituree.ADO
{
    public class VoitureADO
    {
        public static List<Voiture> GetAll()
        {
            List<Voiture> liste = new List<Voiture>();
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = "SELECT * FROM Voitures ORDER BY Marque, Modele";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    liste.Add(new Voiture
                    {
                        Id = (int)reader["Id"],
                        Matricule = reader["Matricule"].ToString(),
                        Marque = reader["Marque"].ToString(),
                        Modele = reader["Modele"].ToString(),
                        Annee = (int)reader["Annee"],
                        PrixParJour = (decimal)reader["PrixParJour"],
                        Disponible = (bool)reader["Disponible"],
                        Couleur = reader["Couleur"].ToString(),
                        Kilometrage = (int)reader["Kilometrage"]
                    });
                }
            }
            return liste;
        }

        public static bool Ajouter(Voiture voiture)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = @"INSERT INTO Voitures (Matricule, Marque, Modele, Annee, PrixParJour, Disponible, Couleur, Kilometrage) 
                                VALUES (@Matricule, @Marque, @Modele, @Annee, @PrixParJour, @Disponible, @Couleur, @Kilometrage)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Matricule", voiture.Matricule);
                cmd.Parameters.AddWithValue("@Marque", voiture.Marque);
                cmd.Parameters.AddWithValue("@Modele", voiture.Modele);
                cmd.Parameters.AddWithValue("@Annee", voiture.Annee);
                cmd.Parameters.AddWithValue("@PrixParJour", voiture.PrixParJour);
                cmd.Parameters.AddWithValue("@Disponible", voiture.Disponible);
                cmd.Parameters.AddWithValue("@Couleur", voiture.Couleur);
                cmd.Parameters.AddWithValue("@Kilometrage", voiture.Kilometrage);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool Modifier(Voiture voiture)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = @"UPDATE Voitures SET Matricule=@Matricule, Marque=@Marque, Modele=@Modele, 
                                Annee=@Annee, PrixParJour=@PrixParJour, Disponible=@Disponible, 
                                Couleur=@Couleur, Kilometrage=@Kilometrage WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", voiture.Id);
                cmd.Parameters.AddWithValue("@Matricule", voiture.Matricule);
                cmd.Parameters.AddWithValue("@Marque", voiture.Marque);
                cmd.Parameters.AddWithValue("@Modele", voiture.Modele);
                cmd.Parameters.AddWithValue("@Annee", voiture.Annee);
                cmd.Parameters.AddWithValue("@PrixParJour", voiture.PrixParJour);
                cmd.Parameters.AddWithValue("@Disponible", voiture.Disponible);
                cmd.Parameters.AddWithValue("@Couleur", voiture.Couleur);
                cmd.Parameters.AddWithValue("@Kilometrage", voiture.Kilometrage);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool Supprimer(int id)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = "DELETE FROM Voitures WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static List<Voiture> GetDisponibles()
        {
            List<Voiture> liste = new List<Voiture>();
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = "SELECT * FROM Voitures WHERE Disponible = 1 ORDER BY Marque, Modele";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    liste.Add(new Voiture
                    {
                        Id = (int)reader["Id"],
                        Matricule = reader["Matricule"].ToString(),
                        Marque = reader["Marque"].ToString(),
                        Modele = reader["Modele"].ToString(),
                        Annee = (int)reader["Annee"],
                        PrixParJour = (decimal)reader["PrixParJour"],
                        Disponible = (bool)reader["Disponible"],
                        Couleur = reader["Couleur"].ToString(),
                        Kilometrage = (int)reader["Kilometrage"]
                    });
                }
            }
            return liste;
        }
    }
}