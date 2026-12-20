using LearnerProgress.Data;
using LearnerProgress.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearnerProgress.Repositories.Demonstrations
{
    public class NPlusOneDemo
    {
        private readonly LearnerDbContext _context;

        public NPlusOneDemo(LearnerDbContext context)
        {
            _context = context;
        }

        // Demonstrates the N+1 problem
        public void DemonstrateNPlusOne()
        {
            Console.WriteLine("\n===== N+1 QUERY =====");

            var learners = _context.Learners.ToList();

            foreach (var learner in learners)
            {
                Console.WriteLine(
                    $"{learner.LearnerName}: {learner.Enrollments.Count} Enrollments");
            }
        }

        // Fix 1: Using Include
        public void UsingInclude()
        {
            Console.WriteLine("\n===== FIX USING INCLUDE =====");

            var learners = _context.Learners
                .Include(l => l.Enrollments)
                .ToList();

            foreach (var learner in learners)
            {
                Console.WriteLine(
                    $"{learner.LearnerName}: {learner.Enrollments.Count} Enrollments");
            }
        }

        // Fix 2: Using Projection
        public void UsingProjection()
        {
            Console.WriteLine("\n===== FIX USING PROJECTION =====");

            var learners = _context.Learners
                .Select(l => new
                {
                    l.LearnerName,
                    EnrollmentCount = l.Enrollments.Count
                })
                .ToList();

            foreach (var learner in learners)
            {
                Console.WriteLine(
                    $"{learner.LearnerName}: {learner.EnrollmentCount} Enrollments");
            }
        }
        public List<LearnerEnrollmentReport> GetEnrollmentReportUsingEFCore()
        {
            return _context.Learners
                .Select(l => new LearnerEnrollmentReport
                {
                    LearnerId = l.LearnerId,
                    LearnerName = l.LearnerName,
                    EnrollmentCount = l.Enrollments.Count()
                })
                .ToList();
        }
    }
}