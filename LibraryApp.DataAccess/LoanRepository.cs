using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : IBaseRepository<Loan>
    {
        private string connStr = ConfigurationManager.ConnectionStrings["LibraryDbConn"].ConnectionString;

        public List<Loan> GetAll()
        {
            List<Loan> list = new List<Loan>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Loans", conn);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Loan
                        {
                            LoanId = Convert.ToInt32(r["LoanId"]),
                            BookId = Convert.ToInt32(r["BookId"]),
                            MemberId = Convert.ToInt32(r["MemberId"]),
                            LoanDate = Convert.ToDateTime(r["LoanDate"]),
                            ReturnDate = r["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ReturnDate"])
                        });
                    }
                }
            }
            return list;
        }

        public Loan GetById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Loans WHERE LoanId = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Loan
                        {
                            LoanId = Convert.ToInt32(r["LoanId"]),
                            BookId = Convert.ToInt32(r["BookId"]),
                            MemberId = Convert.ToInt32(r["MemberId"]),
                            LoanDate = Convert.ToDateTime(r["LoanDate"]),
                            ReturnDate = r["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ReturnDate"])
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Loan entity)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES (@bookId, @memberId, @loanDate, @returnDate)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@bookId", entity.BookId);
                cmd.Parameters.AddWithValue("@memberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@loanDate", entity.LoanDate);
                cmd.Parameters.AddWithValue("@returnDate", (object)entity.ReturnDate ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Loan entity)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Loans SET BookId = @bookId, MemberId = @memberId, LoanDate = @loanDate, ReturnDate = @returnDate WHERE LoanId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", entity.LoanId);
                cmd.Parameters.AddWithValue("@bookId", entity.BookId);
                cmd.Parameters.AddWithValue("@memberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@loanDate", entity.LoanDate);
                cmd.Parameters.AddWithValue("@returnDate", (object)entity.ReturnDate ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Loans WHERE LoanId = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}