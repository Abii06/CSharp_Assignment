using Microsoft.Data.SqlClient;
using LearnerProgress.Entities;

namespace LearnerProgress.AdoNet
{
    public class LearnerAdoNetRepository
    {
        private readonly string _connectionString;

        public LearnerAdoNetRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<LearnerEnrollmentReport> GetEnrollmentReport()
        {
            List<LearnerEnrollmentReport> reports = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();

            string query = @"
                SELECT
                    l.LearnerId,
                    l.LearnerName,
                    COUNT(e.EnrollmentId) AS EnrollmentCount
                FROM Learners l
                LEFT JOIN Enrollments e ON l.LearnerId=e.LearnerId
                GROUP BY l.LearnerId,l.LearnerName
                ORDER BY l.LearnerId";

            using SqlCommand command = new SqlCommand(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                reports.Add(new LearnerEnrollmentReport
                {
                    LearnerId = reader.GetInt32(0),
                    LearnerName = reader.GetString(1),
                    EnrollmentCount = reader.GetInt32(2)
                });
            }

            return reports;
        }
    }
}