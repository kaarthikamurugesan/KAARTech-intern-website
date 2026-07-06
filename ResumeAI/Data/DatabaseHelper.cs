using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ResumeAI.Models;

namespace ResumeAI.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // Save Resume
        public void SaveResume(Resume resume)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Resumes
                                (Name, Email, Mobile, College, ResumeFile)
                                VALUES
                                (@Name, @Email, @Mobile, @College, @ResumeFile)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", resume.Name);
                cmd.Parameters.AddWithValue("@Email", resume.Email);
                cmd.Parameters.AddWithValue("@Mobile", resume.Mobile);
                cmd.Parameters.AddWithValue("@College", resume.College);
                cmd.Parameters.AddWithValue("@ResumeFile", resume.ResumeFile ?? string.Empty);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Get All Resumes
        public List<Resume> GetAllResumes()
        {
            List<Resume> resumes = new List<Resume>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Resumes";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Resume resume = new Resume
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Mobile = reader["Mobile"].ToString(),
                        College = reader["College"].ToString(),
                        ResumeFile = reader["ResumeFile"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    };

                    resumes.Add(resume);
                }
            }

            return resumes;
        }

        // Get Resume By Id
        public Resume GetResumeById(int id)
        {
            Resume resume = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Resumes WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    resume = new Resume
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Mobile = reader["Mobile"].ToString(),
                        College = reader["College"].ToString(),
                        ResumeFile = reader["ResumeFile"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    };
                }
            }

            return resume;
        }

        // Update Resume
        public void UpdateResume(Resume resume)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Resumes
                                 SET Name=@Name,
                                     Email=@Email,
                                     Mobile=@Mobile,
                                     College=@College,
                                     ResumeFile=@ResumeFile
                                 WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", resume.Id);
                cmd.Parameters.AddWithValue("@Name", resume.Name);
                cmd.Parameters.AddWithValue("@Email", resume.Email);
                cmd.Parameters.AddWithValue("@Mobile", resume.Mobile);
                cmd.Parameters.AddWithValue("@College", resume.College);
                cmd.Parameters.AddWithValue("@ResumeFile", resume.ResumeFile ?? string.Empty);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        // Delete Resume
        public void DeleteResume(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Resumes WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}