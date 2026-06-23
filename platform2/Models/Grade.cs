namespace platform2.Models
{
    public class Grade
    {
        public int GradeId { get; set; }
        public string GradeValue { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public int StudentId { get; set; }
        public User Student { get; set; }
    }
}
