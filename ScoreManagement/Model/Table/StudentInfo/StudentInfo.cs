using System.ComponentModel.DataAnnotations;

namespace ScoreManagement.Model.Table
{
    public class StudentInfo
    {
        [Key]
        public Guid SMA_Student_Id { get; set; }
        public string? Prefix { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? Student_Id { get; set; }
        public string? Email { get; set; }
        public string? Major_Id { get; set; }
        public bool? Status { get; set; }
    }

    public class StudentSubjectScore
    {
        [Key]
        public string student_id { get; set; }
        public int? sys_subject_no { get; set; }
        public string? subject_id { get; set; }
        public string? subject_name { get; set; }
        public string? active_status { get; set; }
        public string? send_status { get; set; }
    }
}
