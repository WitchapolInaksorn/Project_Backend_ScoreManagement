namespace ScoreManagement.Model
{
    public class StudentInfoResource
    {
        public Guid? SMA_Student_Id { get; set; }
        public string? Prefix { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? Student_Id { get; set; }
        public string? Email { get; set; }
        public string? Major_Id { get; set; }
        public bool? Status { get; set; }

    }

    public class SMA_Noti_View
    {
        public string student_id { get; set; }
        public int sys_subject_no { get; set; }
        public string subject_id { get; set; }
        public string send_status { get; set; }
        public string send_desc { get; set; }
        public string semester { get; set; }
        public string academic_year { get; set; }
        public string section { get; set; }
        public string subject_name { get; set; }
        public DateTime send_time { get; set; }
    }

}
