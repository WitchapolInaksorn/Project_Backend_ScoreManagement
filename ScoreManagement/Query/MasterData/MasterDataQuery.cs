using Microsoft.EntityFrameworkCore;
using ScoreManagement.Entity;
using ScoreManagement.Interfaces;
using ScoreManagement.Model.Table;
using ScoreManagement.Model;
using System.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;

namespace ScoreManagement.Query
{
    public class MasterDataQuery : IMasterDataQuery
    {
        private readonly scoreDB _context;
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public MasterDataQuery(IConfiguration configuration, scoreDB context)
        {
            _context = context;
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("scoreDb")!;
        }
        public async Task<List<SubjectResource>> GetSubjectByTeacher(string username)
        {
            List<SubjectResource> subjects = new List<SubjectResource>();

            string query = "SELECT * FROM Subject WHERE create_by = @username";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            subjects.Add(new SubjectResource
                            {
                                row_id = reader["row_id"] != DBNull.Value ? Convert.ToInt32(reader["row_id"]) : 0,
                                subject_id = reader["subject_id"]?.ToString(),
                                subject_name = reader["subject_name"]?.ToString(),
                                active_status = reader["active_status"]?.ToString(),
                                create_date = reader["create_date"] != DBNull.Value ? Convert.ToDateTime(reader["create_date"]) : null,
                                create_by = reader["create_by"]?.ToString(),
                                update_date = reader["update_date"] != DBNull.Value ? Convert.ToDateTime(reader["update_date"]) : null,
                                update_by = reader["update_by"]?.ToString()
                            });
                        }
                    }
                }
            }

            return subjects;
        }

        public async Task<List<SubjectScoreResource>> GetSubjectScore(int sys_subject_no)
        {
            List<SubjectScoreResource> scores = new List<SubjectScoreResource>();

            string query = @"
        SELECT 
            sys_subject_no,
            student_id,
            seat_no,
            accumulated_score,
            midterm_score,
            final_score,
            active_status,
            create_date,
            create_by,
            update_date,
            update_by
        FROM SubjectScore
        WHERE sys_subject_no = @sys_subject_no
        AND active_status = 'active'
        ORDER BY seat_no
    ";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@sys_subject_no", sys_subject_no);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            scores.Add(new SubjectScoreResource
                            {
                                sys_subject_no = reader["sys_subject_no"] != DBNull.Value ? Convert.ToInt32(reader["sys_subject_no"]) : 0,
                                student_id = reader["student_id"]?.ToString(),
                                seat_no = reader["seat_no"]?.ToString(),
                                accumulated_score = reader["accumulated_score"] != DBNull.Value ? Convert.ToDecimal(reader["accumulated_score"]) : null,
                                midterm_score = reader["midterm_score"] != DBNull.Value ? Convert.ToDecimal(reader["midterm_score"]) : null,
                                final_score = reader["final_score"] != DBNull.Value ? Convert.ToDecimal(reader["final_score"]) : null,
                                active_status = reader["active_status"]?.ToString(),
                                create_date = reader["create_date"] != DBNull.Value ? Convert.ToDateTime(reader["create_date"]) : null,
                                create_by = reader["create_by"]?.ToString(),
                                update_date = reader["update_date"] != DBNull.Value ? Convert.ToDateTime(reader["update_date"]) : null,
                                update_by = reader["update_by"]?.ToString()
                            });
                        }
                    }
                }
            }

            return scores;
        }


        public async Task<List<SubjectScoreResource>> GetStudentScore([FromBody] SubjectScoreRequest request)
        {
            List<SubjectScoreResource> scores = new List<SubjectScoreResource>();

            string query = @"
        SELECT 
            sys_subject_no,
            student_id,
            seat_no,
            accumulated_score,
            midterm_score,
            final_score,
            active_status,
            create_date,
            create_by,
            update_date,
            update_by
        FROM SubjectScore
        WHERE sys_subject_no = @sys_subject_no
        AND student_id = @student_id
        AND active_status = 'active'
        ORDER BY seat_no
    ";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@sys_subject_no", request.sys_subject_no);
                    command.Parameters.AddWithValue("@student_id", request.student_id ?? (object)DBNull.Value);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            scores.Add(new SubjectScoreResource
                            {
                                sys_subject_no = reader["sys_subject_no"] != DBNull.Value ? Convert.ToInt32(reader["sys_subject_no"]) : 0,
                                student_id = reader["student_id"]?.ToString(),
                                seat_no = reader["seat_no"]?.ToString(),
                                accumulated_score = reader["accumulated_score"] != DBNull.Value ? Convert.ToDecimal(reader["accumulated_score"]) : null,
                                midterm_score = reader["midterm_score"] != DBNull.Value ? Convert.ToDecimal(reader["midterm_score"]) : null,
                                final_score = reader["final_score"] != DBNull.Value ? Convert.ToDecimal(reader["final_score"]) : null,
                                active_status = reader["active_status"]?.ToString(),
                                create_date = reader["create_date"] != DBNull.Value ? Convert.ToDateTime(reader["create_date"]) : null,
                                create_by = reader["create_by"]?.ToString(),
                                update_date = reader["update_date"] != DBNull.Value ? Convert.ToDateTime(reader["update_date"]) : null,
                                update_by = reader["update_by"]?.ToString()
                            });
                        }
                    }
                }
            }

            return scores;
        }

        public async Task<StudentResource?> GetStudentById(string studentId)
        {
            string query = @"
        SELECT TOP 1
            row_id,
            student_id,
            firstname,
            lastname,
            major_code,
            email,
            active_status,
            create_date,
            create_by,
            update_date,
            update_by
        FROM Student
        WHERE student_id = @student_id
        AND active_status = 'active'
    ";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@student_id", studentId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new StudentResource
                            {
                                row_id = reader["row_id"] != DBNull.Value ? Convert.ToInt32(reader["row_id"]) : 0,
                                student_id = reader["student_id"]?.ToString(),
                                firstname = reader["firstname"]?.ToString(),
                                lastname = reader["lastname"]?.ToString(),
                                major_code = reader["major_code"]?.ToString(),
                                email = reader["email"]?.ToString(),
                                active_status = reader["active_status"]?.ToString(),
                                create_date = reader["create_date"] != DBNull.Value ? Convert.ToDateTime(reader["create_date"]) : null,
                                create_by = reader["create_by"]?.ToString(),
                                update_date = reader["update_date"] != DBNull.Value ? Convert.ToDateTime(reader["update_date"]) : null,
                                update_by = reader["update_by"]?.ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        public Task<List<SystemParam>> GetSystemParams(string reference)
        {
            return _context.SystemParams.Where(x => x.byte_reference!.Equals(reference) && x.active_status == "active"
                            ).ToListAsync();
        }

        public Task<Dictionary<string, string>> GetLanguage(string language)
        {
            return _context.Languages
                .Where(l => l.language_code == language)
                .ToDictionaryAsync(l => l.message_key, l => l.message_content);
        }

        public Task<List<EmailPlaceholder>> GetEmailPlaceholder()
        {
            return _context.EmailPlaceholders.Where(x => x.active_status == "active").ToListAsync();
        }

        public Task<List<EmailTemplate>> GetEmailTemplate(string username)
        {
            var basicTemplates = _context.EmailTemplates.Where(x => x.is_private == false && x.active_status == "active");

            var privateTemplates = _context.EmailTemplates.Join(
                    _context.UserEmailTemplates,
                    et => et.template_id,
                    ut => ut.template_id,
                    (et, ut) => new { et, ut }
                )
                .Where(x => x.ut.username == username && x.et.is_private == true && x.et.active_status == "active").Select(x => x.et);
            var combinedTemplates = basicTemplates.Union(privateTemplates).ToListAsync();

            return combinedTemplates;
        }
        public async Task<Dictionary<string, int?>> GetDefaultEmailTemplate(string username)
        {
            //var defaultTemplates = await _context.UserEmailTemplates.Where(x => x.is_default == true && x.username == username && x.active_status == "active")
            //    .Select(x => new { x.template_id})
            //    .FirstOrDefaultAsync();
            var defaultTemplates = await _context.UserDefaultEmailTemplates.Where(x => x.username == username && x.active_status == "active")
                .Select(x => new { x.template_id })
                .FirstOrDefaultAsync();

            return new Dictionary<string, int?>
            {
                { "defaultTemplate_id", defaultTemplates?.template_id }
            };
        }
        public async Task<List<SubjectResponse>> GetSubject()
        {
            return await _context.Subjects.Where(x => x.active_status == "active")
                .OrderByDescending(x => x.update_date)
                .Select(x => new SubjectResponse
                {
                    subject_id = x.subject_id,
                    subject_name = x.subject_name,
                })
                .ToListAsync();
        }
        public async Task<List<NotificationTemplateResponse>> GetNotifyTemplate()
        {
            return await _context.NotificationTemplates.Where(x => x.active_status == "active")
                .Select(x => new NotificationTemplateResponse
                {
                    template_id = x.template_id,
                    html_content = x.html_content,
                })
                .ToListAsync();
        }
        public async Task<List<TeacherResponse>> GetTeacher()
        {
            return await _context.Users.Where(x => x.active_status == "active" && x.role == 2)
                .Select(x => new TeacherResponse
                {
                    TeacherCode = x.teacher_code,
                    TeacherName = $"{x.firstname} {x.lastname}",
                })
                .ToListAsync();
        }
    }
}
