using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using locationvoituree.Entities;

namespace locationvoituree.ADO
{
    public class LocationADO
    {
        public static List<Location> GetAll()
        {
            List<Location> liste = new List<Location>();
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = @"SELECT L.*, C.Nom + ' ' + C.Prenom AS NomClient, 
                                V.Matricule, V.Marque + ' ' + V.Modele AS MarqueModele
                                FROM Locations L
                                INNER JOIN Clients C ON L.IdClient = C.Id
                                INNER JOIN Voitures V ON L.IdVoiture = V.Id
                                ORDER BY L.DateDebut DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    liste.Add(new Location
                    {
                        Id = (int)reader["Id"],
                        IdVoiture = (int)reader["IdVoiture"],
                        IdClient = (int)reader["IdClient"],
                        DateDebut = (DateTime)reader["DateDebut"],
                        DateFin = (DateTime)reader["DateFin"],
                        PrixTotal = (decimal)reader["PrixTotal"],
                        Statut = reader["Statut"].ToString(),
                        Remarques = reader["Remarques"].ToString(),
                        NomClient = reader["NomClient"].ToString(),
                        MatriculeVoiture = reader["Matricule"].ToString(),
                        MarqueModele = reader["MarqueModele"].ToString()
                    });
                }
            }
            return liste;
        }

        public static bool Ajouter(Location location)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                SqlTransaction transaction = null;
                try
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    string query = @"INSERT INTO Locations (IdVoiture, IdClient, DateDebut, DateFin, PrixTotal, Statut, Remarques) 
                                    VALUES (@IdVoiture, @IdClient, @DateDebut, @DateFin, @PrixTotal, @Statut, @Remarques)";
                    SqlCommand cmd = new SqlCommand(query, conn, transaction);
                    cmd.Parameters.AddWithValue("@IdVoiture", location.IdVoiture);
                    cmd.Parameters.AddWithValue("@IdClient", location.IdClient);
                    cmd.Parameters.AddWithValue("@DateDebut", location.DateDebut);
                    cmd.Parameters.AddWithValue("@DateFin", location.DateFin);
                    cmd.Parameters.AddWithValue("@PrixTotal", location.PrixTotal);
                    cmd.Parameters.AddWithValue("@Statut", location.Statut);
                    cmd.Parameters.AddWithValue("@Remarques", location.Remarques ?? "");
                    cmd.ExecuteNonQuery();

                    string updateQuery = "UPDATE Voitures SET Disponible = 0 WHERE Id = @IdVoiture";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn, transaction);
                    updateCmd.Parameters.AddWithValue("@IdVoiture", location.IdVoiture);
                    updateCmd.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    if (transaction != null)
                        transaction.Rollback();
                    return false;
                }
            }
        }

        public static bool Modifier(Location location)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = @"UPDATE Locations SET IdVoiture=@IdVoiture, IdClient=@IdClient, 
                                DateDebut=@DateDebut, DateFin=@DateFin, PrixTotal=@PrixTotal, 
                                Statut=@Statut, Remarques=@Remarques WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", location.Id);
                cmd.Parameters.AddWithValue("@IdVoiture", location.IdVoiture);
                cmd.Parameters.AddWithValue("@IdClient", location.IdClient);
                cmd.Parameters.AddWithValue("@DateDebut", location.DateDebut);
                cmd.Parameters.AddWithValue("@DateFin", location.DateFin);
                cmd.Parameters.AddWithValue("@PrixTotal", location.PrixTotal);
                cmd.Parameters.AddWithValue("@Statut", location.Statut);
                cmd.Parameters.AddWithValue("@Remarques", location.Remarques ?? "");
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool TerminerLocation(int idLocation, int idVoiture)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                SqlTransaction transaction = null;
                try
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    string query = "UPDATE Locations SET Statut = 'Terminée' WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, conn, transaction);
                    cmd.Parameters.AddWithValue("@Id", idLocation);
                    cmd.ExecuteNonQuery();

                    string updateQuery = "UPDATE Voitures SET Disponible = 1 WHERE Id = @IdVoiture";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn, transaction);
                    updateCmd.Parameters.AddWithValue("@IdVoiture", idVoiture);
                    updateCmd.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    if (transaction != null)
                        transaction.Rollback();
                    return false;
                }
            }
        }

        public static bool Supprimer(int id)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = "DELETE FROM Locations WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static List<Location> GetLocationsEnCours()
        {
            List<Location> liste = new List<Location>();
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = @"SELECT L.*, C.Nom + ' ' + C.Prenom AS NomClient, 
                                V.Matricule, V.Marque + ' ' + V.Modele AS MarqueModele
                                FROM Locations L
                                INNER JOIN Clients C ON L.IdClient = C.Id
                                INNER JOIN Voitures V ON L.IdVoiture = V.Id
                                WHERE L.Statut = 'En cours'
                                ORDER BY L.DateFin";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    liste.Add(new Location
                    {
                        Id = (int)reader["Id"],
                        IdVoiture = (int)reader["IdVoiture"],
                        IdClient = (int)reader["IdClient"],
                        DateDebut = (DateTime)reader["DateDebut"],
                        DateFin = (DateTime)reader["DateFin"],
                        PrixTotal = (decimal)reader["PrixTotal"],
                        Statut = reader["Statut"].ToString(),
                        Remarques = reader["Remarques"].ToString(),
                        NomClient = reader["NomClient"].ToString(),
                        MatriculeVoiture = reader["Matricule"].ToString(),
                        MarqueModele = reader["MarqueModele"].ToString()
                    });
                }
            }
            return liste;
        }
    }
}