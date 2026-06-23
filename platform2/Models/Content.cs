namespace platform2.Models
{
    public class Content
    {
        public int ContentId { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string FilePath { get; set; }
        public int LessonId { get; set; }
        public Lesson Lesson { get; set; }
    }
}
