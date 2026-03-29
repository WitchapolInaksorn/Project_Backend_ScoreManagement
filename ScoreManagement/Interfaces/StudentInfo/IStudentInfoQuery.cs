using ScoreManagement.Model.Table;
using ScoreManagement.Model;

namespace ScoreManagement.Interfaces
{
    public interface IStudentInfoQuery
    {
        Task<StudentInfo?> GetStudentInfo(string email);
        Task<bool> InsertStudent(StudentInfoResource resource);
    }


}
