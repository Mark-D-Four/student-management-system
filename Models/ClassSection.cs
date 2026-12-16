using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class ClassSection
    {
        [Key]
        public int ClassId { get; set; }

        public string ClassName { get; set; }

        public string Section { get; set; }
    }
}