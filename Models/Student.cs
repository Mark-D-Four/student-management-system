using System;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        public string Name { get; set; }

        public DateTime DOB { get; set; }

        public string Gender { get; set; }

        public string Mobile { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }
    }
}