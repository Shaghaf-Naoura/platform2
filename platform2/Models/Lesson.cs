namespace platform2.Models
{
    public class Lesson
    {
        public int LessonId { get; set; }
        public string Title { get; set; }
        public string ContentText { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public ICollection<Content> Content { get; set; }=new List<Content>();
    }
}
