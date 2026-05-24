using System;

namespace BlogV1.Models
{
    public class Contact
    {
        public int Id { get; set; }
        public DateTime CreateAt { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
        public string Status { get; set; } = "Yeni";
    }
}