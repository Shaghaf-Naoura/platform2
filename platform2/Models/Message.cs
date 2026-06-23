namespace platform2.Models
{
    public class Message
    {
        public int MessageId { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public int ReceiverId { get; set; }
        public User Receiver { get; set; }
        public int SenderId { get; set; }
        public User Sender { get; set; }
    }
}
