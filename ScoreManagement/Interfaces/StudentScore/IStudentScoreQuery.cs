using ScoreManagement.Model;
using ScoreManagement.Model.ScoreAnnoucement;
using ScoreManagement.Model.Table;

namespace ScoreManagement.Interfaces
{
    public interface IStudentScoreQuery
    {
        Task<PlaceholderMappingResponse> GetPlaceholderMapping(string placeholderKey);
        Task<string> GetFieldValue(SubjectDetail subjectDetail, string studentId, string sourceTable, string fieldName, string condition, string username);
        Task<bool> UpdateTemplateEmail(EmailTemplateResource resource);
        Task<bool> CreateTemplateEmail(EmailTemplateResource resource);
        Task<bool> DeleteTemplateEmail(EmailTemplateResource resource);
        Task<int> DeleteNotificationByDate(DateTime date);
        Task<int> DeleteAllNotificationLog(string studentId);
        Task InsertNotificationLog(
    string studentId,
    string subjectId,
    string sendStatus,
    string sendDesc,
    string semester,
    string academicYear,
    string section
);
        Task<bool> SetDefaultTemplateEmail(EmailTemplateResource resource);
        Task<(bool isSuccess, List<string> failedStudentIds)> UploadStudentScore(UploadScoreResource resource, string username);
        Task<bool> UpdateSendEmail(SubjectDetail resource, string studentId, string username, int send_status, string send_desc = "");
        Task<string> GetEmailStudent(string student_id);
        Task<List<ScoreAnnoucementResource>> GetScoreAnnoucementByConditionQuery(ScoreAnnoucementResource resource);
        Task<bool> DeleteScoreQuery(ScoreAnnoucementResource resource);
        Task<int> InsertNotification(NotificationResource resource);
        Task<NotificationResponse<string>> GetLatestNotification(int notificationId);
    }
}
