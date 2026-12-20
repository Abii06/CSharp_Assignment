
namespace LearnerProgress.Entities
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public int LearnerId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; } = string.Empty;

        public virtual Learner Learner { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
    }
}
