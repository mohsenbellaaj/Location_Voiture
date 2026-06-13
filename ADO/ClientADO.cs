using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using locationvoituree.Entities;

namespace locationvoituree.ADO
{
    public class ClientADO
    {
        public static List<Client> GetAll()
        {
            List<Client> liste = new List<Client>();
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = "SELECT * FROM Clients ORDER BY Nom, Prenom";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    liste.Add(new Client
                    {
                        Id = (int)reader["Id"],
                        Nom = reader["Nom"].ToString(),
                        Prenom = reader["Prenom"].ToString(),
                        CIN = reader["CIN"].ToString(),
                        Telephone = reader["Telephone"].ToString(),
                        Email = reader["Email"].ToString(),
                        Adresse = reader["Adresse"].ToString(),
                        DateNaissance = (DateTime)reader["DateNaissance"],
                        NumeroPermis = reader["NumeroPermis"].ToString()
                    });
                }
            }
            return liste;
        }

        public static bool Ajouter(Client client)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = @"INSERT INTO Clients (Nom, Prenom, CIN, Telephone, Email, Adresse, DateNaissance, NumeroPermis) 
                                VALUES (@Nom, @Prenom, @CIN, @Telephone, @Email, @Adresse, @DateNaissance, @NumeroPermis)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nom", client.Nom);
                cmd.Parameters.AddWithValue("@Prenom", client.Prenom);
                cmd.Parameters.AddWithValue("@CIN", client.CIN);
                cmd.Parameters.AddWithValue("@Telephone", client.Telephone);
                cmd.Parameters.AddWithValue("@Email", client.Email ?? "");
                cmd.Parameters.AddWithValue("@Adresse", client.Adresse ?? "");
                cmd.Parameters.AddWithValue("@DateNaissance", client.DateNaissance);
                cmd.Parameters.AddWithValue("@NumeroPermis", client.NumeroPermis);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool Modifier(Client client)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = @"UPDATE Clients SET Nom=@Nom, Prenom=@Prenom, CIN=@CIN, Telephone=@Telephone, 
                                Email=@Email, Adresse=@Adresse, DateNaissance=@DateNaissance, NumeroPermis=@NumeroPermis 
                                WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", client.Id);
                cmd.Parameters.AddWithValue("@Nom", client.Nom);
                cmd.Parameters.AddWithValue("@Prenom", client.Prenom);
                cmd.Parameters.AddWithValue("@CIN", client.CIN);
                cmd.Parameters.AddWithValue("@Telephone", client.Telephone);
                cmd.Parameters.AddWithValue("@Email", client.Email ?? "");
                cmd.Parameters.AddWithValue("@Adresse", client.Adresse ?? "");
                cmd.Parameters.AddWithValue("@DateNaissance", client.DateNaissance);
                cmd.Parameters.AddWithValue("@NumeroPermis", client.NumeroPermis);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool Supprimer(int id)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                string query = "DELETE FROM Clients WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}