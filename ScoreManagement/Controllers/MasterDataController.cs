using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ScoreManagement.Controllers.Base;
using ScoreManagement.Entity;
using ScoreManagement.Interfaces;
using ScoreManagement.Model;
using ScoreManagement.Model.Table;
using ScoreManagement.Query;

namespace ScoreManagement.Controllers
{
    [AllowAnonymous]
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MasterDataController : BaseController
    {
        private readonly scoreDB _context;
        private readonly IMasterDataQuery _masterDataQuery;
        private readonly IStudentScoreQuery _studentScoreQuery;
        public MasterDataController(scoreDB context, IMasterDataQuery masterDataQuery, IStudentScoreQuery studentScoreQuery)
        {
            _context = context;
            _masterDataQuery = masterDataQuery;
            _studentScoreQuery = studentScoreQuery;
        }
        [AllowAnonymous]
        [HttpGet("Language")]
        public async Task<IActionResult> GetLanguage(string language)
        {
            bool isSuccess = false;
            string message = string.Empty;
            Dictionary<string, string> translation = new Dictionary<string, string>();
            try
            {
                translation = await _masterDataQuery.GetLanguage(language);
                if (translation.Count > 0)
                {
                    isSuccess = true;
                }
                else
                {
                    message = "Data not found.";
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            var response = ApiResponse(
                isSuccess: isSuccess,
                messageDescription: message,
                objectResponse: translation
            );
            return StatusCode(200, response);
        }

        [AllowAnonymous]
        [HttpGet("GetStudentSubjectScore/{student_id}")]
        public async Task<IActionResult> GetStudentSubjectScore(string student_id)
        {
            var result = await _context.StudentSubjectScores
                .Where(x => x.student_id == student_id)
                .ToListAsync();

            if (result == null || result.Count == 0)
                return NotFound("ไม่พบข้อมูล");

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("GetStudentNotification/{student_id}")]
        public async Task<IActionResult> GetStudentNotification(string student_id)
        {
            var result = await _context.SMA_Noti_View
                .Where(x => x.student_id == student_id)
                .OrderByDescending(x => x.send_time)
                .ToListAsync();

            if (result == null || result.Count == 0)
                return NotFound("ไม่พบข้อมูล");

            return Ok(result);
        }
        [HttpDelete("DeleteNotificationByDate")]
        public async Task<IActionResult> DeleteNotificationByDate(DateTime date)
        {
            try
            {
                var result = await _studentScoreQuery.DeleteNotificationByDate(date);
                return Ok($"ลบ {result} รายการ");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("DeleteAllNotification/{student_id}")]
        public async Task<IActionResult> DeleteAllNotification(string student_id)
        {
            try
            {
                var result = await _studentScoreQuery.DeleteAllNotificationLog(student_id);

                return Ok($"ลบทั้งหมด {result} รายการ");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet("GetSubjectByTeacher/{username}")]
        public async Task<IActionResult> GetSubjectByTeacher(string username)
        {
            var subjects = await _masterDataQuery.GetSubjectByTeacher(username);

            return Ok(subjects);
        }

        [HttpPost("GetSubjectNo")]
        public async Task<IActionResult> GetSubjectNo([FromBody] SubjectNoRequest request)
        {
            var maxNo = await _context.SubjectHeaders
                    .Where(x =>
                        x.subject_id == request.subject_id &&
                        x.academic_year == request.academic_year &&
                        x.semester == request.semester &&
                        x.section == request.section)
                    .MaxAsync(x => x.sys_subject_no);

            return Ok(maxNo);
        }


        [HttpGet("GetSubjectScore/{sys_subject_no}")]
        public async Task<IActionResult> GetSubjectScore(int sys_subject_no)
        {
            var result = await _masterDataQuery.GetSubjectScore(sys_subject_no);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetStudentById/{studentId}")]
        public async Task<IActionResult> GetStudentById(string studentId)
        {
            var student = await _masterDataQuery.GetStudentById(studentId);

            if (student == null)
                return NotFound("Student not found");

            return Ok(student);
        }
        [HttpPost("GetStudentScore")]
        public async Task<List<SubjectScoreResource>> GetStudentScore([FromBody] SubjectScoreRequest request)
        {
            var result = await _masterDataQuery.GetStudentScore(request);

            return result;
        }

        //[AllowAnonymous]
        [HttpGet("SystemParam")]
        public async Task<IActionResult> Masterdata(string reference)
        {
            List<SystemParam> lst = new List<SystemParam>();
            var message = string.Empty;
            var isSuccess = false;
            try
            {
                List<SystemParam> data = await _masterDataQuery.GetSystemParams(reference);
                if (data.Count > 0)
                {

                    data.ForEach(x =>
                    {
                        SystemParam md = new SystemParam();
                        md.byte_code = x.byte_code;
                        md.byte_desc_th = x.byte_desc_th;
                        md.byte_desc_en = x.byte_desc_en;
                        lst.Add(md);
                    });
                    isSuccess = true;
                    //resource.response.data = lst;
                }
                else
                {
                    message = "data not found";
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            //if (!string.IsNullOrEmpty(ErrorMessage.ErrorText))
            //    resource.response.ErrorMessage.Add(ErrorMessage.ErrorText);
            var response = ApiResponse(
                isSuccess: isSuccess,
                messageDescription: message,
                objectResponse: lst
            );
            return StatusCode(200, response);
        }

        //[AllowAnonymous]
        [HttpGet("EmailPlaceholder")]
        public async Task<IActionResult> GetEmailPlaceholder()
        {
            bool isSuccess = false;
            string message = string.Empty;
            List<EmailPlaceholder> placeholders = new List<EmailPlaceholder>();
            try
            {
                placeholders = await _masterDataQuery.GetEmailPlaceholder();
                if (placeholders.Count > 0)
                {
                    isSuccess = true;
                }
                else
                {
                    message = "Data not found.";
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            var response = ApiResponse(
                isSuccess: isSuccess,
                messageDescription: message,
                objectResponse: placeholders
            );
            return StatusCode(200, response);
        }

        [AllowAnonymous]
        [HttpGet("EmailTemplate")]
        public async Task<IActionResult> GetEmailTemplate(string username)
        {
            bool isSuccess = false;
            string message = string.Empty;
            EmailTemplateGroup groupedTemplates = new EmailTemplateGroup();
            try
            {
                List<EmailTemplate> templates = await _masterDataQuery.GetEmailTemplate(username);
                if (templates.Count > 0)
                {
                    isSuccess = true;
                }
                else
                {
                    message = "Data not found.";
                }
                Dictionary<string, int?> defaultTemplate = await _masterDataQuery.GetDefaultEmailTemplate(username);

                groupedTemplates = new EmailTemplateGroup
                {
                    PrivateTemplates = templates
                        .Where(x => x.is_private)
                        .Select(x => new TemplateCollection
                        {
                            TemplateId = x.template_id,
                            TemplateName = x.template_name,
                            Detail = new TemplateDetail
                            {
                                Subject = x.subject,
                                Body = x.body.Replace("\\n", "\n").Replace("\\t", "\t")
                            }
                        }).ToList(),
                    BasicTemplates = templates
                        .Where(x => !x.is_private)
                        .Select(x => new TemplateCollection
                        {
                            TemplateId = x.template_id,
                            TemplateName = x.template_name,
                            Detail = new TemplateDetail
                            {
                                Subject = x.subject,
                                Body = x.body.Replace("\\n", "\n").Replace("\\t", "\t")
                            }
                        }).ToList(),
                    DefaultTemplates = defaultTemplate
                };
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            var response = ApiResponse(
                isSuccess: isSuccess,
                messageDescription: message,
                objectResponse: groupedTemplates
            );
            return StatusCode(200, response);
        }

        //[AllowAnonymous]
        [HttpGet("Subject")]
        public async Task<IActionResult> GetSubject()
        {
            bool isSuccess = false;
            string message = string.Empty;
            List<SubjectResponse> subjects = new List<SubjectResponse>();
            try
            {
                subjects = await _masterDataQuery.GetSubject();
                if (subjects.Count > 0)
                {
                    isSuccess = true;
                }
                else
                {
                    message = "Data not found.";
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            var response = ApiResponse(
                isSuccess: isSuccess,
                messageDescription: message,
                objectResponse: subjects
            );
            return StatusCode(200, response);
        }

        [HttpGet("NotifyTemplate")]
        public async Task<IActionResult> GetNotifyTemplate()
        {
            bool isSuccess = false;
            string message = string.Empty;
            List<NotificationTemplateResponse> templates = new List<NotificationTemplateResponse>();
            try
            {
                templates = await _masterDataQuery.GetNotifyTemplate();
                if (templates.Count > 0)
                {
                    isSuccess = true;
                }
                else
                {
                    message = "Data not found.";
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            var response = ApiResponse(
                isSuccess: isSuccess,
                messageDescription: message,
                objectResponse: templates
            );
            return StatusCode(200, response);
        }

        [HttpGet("Teacher")]
        public async Task<IActionResult> GetTeacher()
        {
            bool isSuccess = false;
            string message = string.Empty;
            List<TeacherResponse> teachers = new List<TeacherResponse>();
            try
            {
                teachers = await _masterDataQuery.GetTeacher();
                if (teachers.Count > 0)
                {
                    isSuccess = true;
                }
                else
                {
                    message = "Data not found.";
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            var response = ApiResponse(
                isSuccess: isSuccess,
                messageDescription: message,
                objectResponse: teachers
            );
            return StatusCode(200, response);
        }
    }
}
