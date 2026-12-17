using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBaseRepository<Book>
    {
        private string connStr = ConfigurationManager.ConnectionStrings["LibraryDbConn"].ConnectionString;

        public List<Book> GetAll()
        {
            List<Book> list = new List<Book>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Books", conn);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Book
                        {
                            BookId = Convert.ToInt32(r["BookId"]),
                            Title = r["Title"].ToString(),
                            PublishYear = Convert.ToInt32(r["PublishYear"]),
                            AuthorId = Convert.ToInt32(r["AuthorId"]),
                            Price = Convert.ToDecimal(r["Price"])
                        });
                    }
                }
            }
            return list;
        }

        public Book GetById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Books WHERE BookId = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Book
                        {
                            BookId = Convert.ToInt32(r["BookId"]),
                            Title = r["Title"].ToString(),
                            PublishYear = Convert.ToInt32(r["PublishYear"]),
                            AuthorId = Convert.ToInt32(r["AuthorId"]),
                            Price = Convert.ToDecimal(r["Price"])
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Book entity)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Books (Title, PublishYear, AuthorId, Price) VALUES (@title, @year, @authorId, @price)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", entity.Title);
                cmd.Parameters.AddWithValue("@year", entity.PublishYear);
                cmd.Parameters.AddWithValue("@authorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@price", entity.Price);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Book entity)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Books SET Title = @title, PublishYear = @year, AuthorId = @authorId, Price = @price WHERE BookId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", entity.BookId);
                cmd.Parameters.AddWithValue("@title", entity.Title);
                cmd.Parameters.AddWithValue("@year", entity.PublishYear);
                cmd.Parameters.AddWithValue("@authorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@price", entity.Price);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Books WHERE BookId = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}