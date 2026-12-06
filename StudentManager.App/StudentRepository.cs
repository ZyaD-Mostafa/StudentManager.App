using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentManager.App
{
    public class StudentRepository
    {
        public DataTable GetAll(string searchQuery = "")
        {
            DataTable table = new DataTable();
            string sql = @"SELECT Id, Name, Age, Major, Grade
                           FROM Students
                           WHERE (@q = '' OR Name LIKE @pattern OR Major LIKE @pattern)
                           ORDER BY Id DESC;";

            using (SqlConnection conn = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                string trimmed = (searchQuery ?? string.Empty).Trim();
                cmd.Parameters.Add("@q", SqlDbType.NVarChar, 50).Value = trimmed;
                cmd.Parameters.Add("@pattern", SqlDbType.NVarChar, 52).Value = $"%{trimmed}%";

                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        public void Insert(string name, int age, string major, decimal grade)
        {
            string sql = @"INSERT INTO Students (Name, Age, Major, Grade)
                           VALUES (@Name, @Age, @Major, @Grade);";

            using (SqlConnection conn = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = name;
                cmd.Parameters.Add("@Age", SqlDbType.Int).Value = age;
                cmd.Parameters.Add("@Major", SqlDbType.NVarChar, 30).Value = major;
                cmd.Parameters.Add("@Grade", SqlDbType.Decimal).Value = grade;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(int id, string name, int age, string major, decimal grade)
        {
            string sql = @"UPDATE Students
                           SET Name = @Name, Age = @Age, Major = @Major, Grade = @Grade
                           WHERE Id = @Id;";

            using (SqlConnection conn = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = name;
                cmd.Parameters.Add("@Age", SqlDbType.Int).Value = age;
                cmd.Parameters.Add("@Major", SqlDbType.NVarChar, 30).Value = major;
                cmd.Parameters.Add("@Grade", SqlDbType.Decimal).Value = grade;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Students WHERE Id = @Id;";

            using (SqlConnection conn = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public (int count, double average) GetStatistics()
        {
            int count = 0;
            double average = 0.0;

            using (SqlConnection conn = Db.GetConnection())
            {
                conn.Open();

                using (SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM Students;", conn))
                {
                    object countResult = countCmd.ExecuteScalar();
                    if (countResult != null && countResult != DBNull.Value)
                        count = Convert.ToInt32(countResult);
                }

                if (count > 0)
                {
                    using (SqlCommand avgCmd = new SqlCommand("SELECT AVG(CAST(Grade AS FLOAT)) FROM Students;", conn))
                    {
                        object avgResult = avgCmd.ExecuteScalar();
                        if (avgResult != null && avgResult != DBNull.Value)
                            average = Convert.ToDouble(avgResult);
                    }
                }
            }

            return (count, average);
        }
    }
}
