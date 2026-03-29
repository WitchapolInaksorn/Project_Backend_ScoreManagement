using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ScoreManagement.Interfaces;
using ScoreManagement.Model;
using ScoreManagement.Model.Table;
namespace ScoreManagement.Query

{
    public class StudentInfoQuery : IStudentInfoQuery
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public StudentInfoQuery(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("scoreDb")!;
        }

        public async Task<StudentInfo?> GetStudentInfo(string email)
        {
            StudentInfo? user = null;

            string query = @"
        SELECT TOP 1
            [SMA_Student_Id],
            [Prefix],
            [Firstname],
            [Lastname],
            [Student_Id],
            [Email],
            [Major_Id],
            [Status]
        FROM [SMA_Student]
        WHERE Email = @Email
        AND Status = 1
    ";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@Email", email);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            user = new StudentInfo
                            {
                                SMA_Student_Id = reader["SMA_Student_Id"] != DBNull.Value
                                    ? (Guid)reader["SMA_Student_Id"] : Guid.Empty,

                                Prefix = reader["Prefix"]?.ToString(),
                                Firstname = reader["Firstname"]?.ToString(),
                                Lastname = reader["Lastname"]?.ToString(),
                                Student_Id = reader["Student_Id"]?.ToString(),
                                Email = reader["Email"]?.ToString(),
                                Major_Id = reader["Major_Id"]?.ToString(),

                                Status = reader["Status"] != DBNull.Value
                                    ? Convert.ToBoolean(reader["Status"]) : false
                            };
                        }
                    }
                }
            }

            return user;
        }

        public async Task<bool> InsertStudent(StudentInfoResource resource)
        {
            string query = @"
        INSERT INTO [SMA_Student]
        (
            [SMA_Student_Id],
            [Prefix],
            [Firstname],
            [Lastname],
            [Student_Id],
            [Email],
            [Major_Id],
            [Status]
        )
        VALUES
        (
            @SMA_Student_Id,
            @Prefix,
            @Firstname,
            @Lastname,
            @Student_Id,
            @Email,
            @Major_Id,
            @Status
        )
    ";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SMA_Student_Id", Guid.NewGuid());
                    command.Parameters.AddWithValue("@Prefix", resource.Prefix ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Firstname", resource.Firstname ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Lastname", resource.Lastname ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Student_Id", resource.Student_Id ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Email", resource.Email ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Major_Id", resource.Major_Id ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Status", true);

                    int rows = await command.ExecuteNonQueryAsync();
                    return rows > 0;
                }
            }
        }


    }
}
