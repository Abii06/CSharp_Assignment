namespace LearnerProgress.Entities
{
    public class LearnerEnrollmentReport
    {
        public int LearnerId { get; set; }
        public string LearnerName { get; set; } = string.Empty;
        public int EnrollmentCount { get; set; }
    }
}