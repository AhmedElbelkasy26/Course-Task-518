using Microsoft.EntityFrameworkCore;

namespace Course_Task.Models
{
    [PrimaryKey("StudentId", "CourseId")]
    public class Enrollment
    {

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public DateTime EnrollmentDate { get; set; }
    }

}
