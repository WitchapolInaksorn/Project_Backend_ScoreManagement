using ScoreManagement.Model.Table;
using ScoreManagement.Model;
using Microsoft.AspNetCore.Mvc;

namespace ScoreManagement.Interfaces
{
    public interface IMasterDataQuery
    {
        Task<List<SystemParam>> GetSystemParams(string reference);
        Task<Dictionary<string, string>> GetLanguage(string language);
        Task<List<SubjectResource>> GetSubjectByTeacher(string username);
        Task<List<SubjectScoreResource>> GetSubjectScore(int sys_subject_no);
        Task<List<SubjectScoreResource>> GetStudentScore([FromBody] SubjectScoreRequest request);
        Task<StudentResource?> GetStudentById(string studentId);
        Task<List<EmailPlaceholder>> GetEmailPlaceholder();
        Task<List<EmailTemplate>> GetEmailTemplate(string username);
        Task<Dictionary<string,int?>> GetDefaultEmailTemplate(string username);
        Task<List<SubjectResponse>> GetSubject();
        Task<List<NotificationTemplateResponse>> GetNotifyTemplate();
        Task<List<TeacherResponse>> GetTeacher();
    }
}
