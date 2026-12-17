using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : IBaseRepository<Member>
    {
        private string connStr = ConfigurationManager.ConnectionStrings["LibraryDbConn"].ConnectionString;

        public List<Member> GetAll()
        {
            List<Member> list = new List<Member>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Members", conn);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Member
                        {
                            MemberId = Convert.ToInt32(r["MemberId"]),
                            FullName = r["FullName"].ToString(),
                            Email = r["Email"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Member GetById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Members WHERE MemberId = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Member
                        {
                            MemberId = Convert.ToInt32(r["MemberId"]),
                            FullName = r["FullName"].ToString(),
                            Email = r["Email"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Member entity)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Members (FullName, Email) VALUES (@fullName, @email)", conn);
                cmd.Parameters.AddWithValue("@fullName", entity.FullName);
                cmd.Parameters.AddWithValue("@email", entity.Email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Member entity)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Members SET FullName = @fullName, Email = @email WHERE MemberId = @id", conn);
                cmd.Parameters.AddWithValue("@id", entity.MemberId);
                cmd.Parameters.AddWithValue("@fullName", entity.FullName);
                cmd.Parameters.AddWithValue("@email", entity.Email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Members WHERE MemberId = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}