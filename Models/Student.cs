using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Course { get; set; }

        [Range(0, 100)]
        public int Math { get; set; }

        [Range(0, 100)]
        public int Science { get; set; }

        [Range(0, 100)]
        public int English { get; set; }

        // Average of subjects
        public double Average => (Math + Science + English) / 3.0;

        // Overall percentage
        public double Percentage => (Math + Science + English) / 300.0 * 100;

        // Result logic:
        // If ANY subject < 40 → FAIL
        public string Result
        {
            get
            {
                if (Math < 40 || Science < 40 || English < 40)
                    return "FAIL";

                return "PASS";
            }
        }

        // Optional: Grade system
        public string Grade
        {
            get
            {
                if (Result == "FAIL") return "F";
                if (Percentage >= 90) return "A+";
                if (Percentage >= 80) return "A";
                if (Percentage >= 70) return "B";
                if (Percentage >= 60) return "C";
                return "D";
            }
        }
    }
}
