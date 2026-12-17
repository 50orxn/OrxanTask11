using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class AuthorRepository : IBaseRepository<Author>
    {
        private string connStr = ConfigurationManager.ConnectionStrings["LibraryDbConn"].ConnectionString;

        public List<Author> GetAll()
        {
            List<Author> list = new List<Author>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Authors", conn);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Author
                        {
                            AuthorId = Convert.ToInt32(r["AuthorId"]),
                            FullName = r["FullName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Author GetById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Authors WHERE AuthorId = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Author
                        {
                            AuthorId = Convert.ToInt32(r["AuthorId"]),
                            FullName = r["FullName"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Author entity)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Authors (FullName) VALUES (@fullName)", conn);
                cmd.Parameters.AddWithValue("@fullName", entity.FullName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Author entity)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Authors SET FullName = @fullName WHERE AuthorId = @id", conn);
                cmd.Parameters.AddWithValue("@id", entity.AuthorId);
                cmd.Parameters.AddWithValue("@fullName", entity.FullName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Authors WHERE AuthorId = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}   