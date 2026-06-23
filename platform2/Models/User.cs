using System.ComponentModel.DataAnnotations.Schema;

namespace platform2.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public ICollection<Course> Courses { get; set; }=new List<Course>();
        public ICollection<Enrollment> Enrollments { get; set;}=new List<Enrollment>();
        public ICollection<Grade> Grades { get; set; } =new List<Grade>();
        [InverseProperty("Sender")]
        public ICollection<Message> SentMessages { get; set; }= new List<Message>();
        [InverseProperty("Receiver")]
        public ICollection<Message> ReceivedMessages { get; set; }=new List<Message>();
    }
}
