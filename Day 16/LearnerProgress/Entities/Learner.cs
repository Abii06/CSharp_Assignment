
namespace LearnerProgress.Entities
{
    public class Learner
    {
        public int LearnerId { get; set; }
        public string LearnerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
