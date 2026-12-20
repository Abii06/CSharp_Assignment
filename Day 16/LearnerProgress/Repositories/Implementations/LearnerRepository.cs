using Microsoft.EntityFrameworkCore;
using LearnerProgress.Data;
using LearnerProgress.Entities;
using LearnerProgress.Repositories.Interfaces;

namespace LearnerProgress.Repositories.Implementations
{
    public class LearnerRepository : ILearnerRepository
    {
        private readonly LearnerDbContext _context;

        public LearnerRepository(LearnerDbContext context)
        {
            _context = context;
        }

        public void AddLearner(Learner learner)
        {
            _context.Learners.Add(learner);
            _context.SaveChanges();
        }

        public void UpdateLearner(Learner learner)
        {
            _context.Learners.Update(learner);
            _context.SaveChanges();
        }

        public void DeleteLearner(int learnerId)
        {
            var learner = _context.Learners.Find(learnerId);

            if (learner != null)
            {
                _context.Learners.Remove(learner);
                _context.SaveChanges();
            }
        }

        public List<Learner> GetAllLearners()
        {
            return _context.Learners
                .AsNoTracking()
                .ToList();
        }

        public Learner? GetLearnerById(int learnerId)
        {
            return _context.Learners
                .AsNoTracking()
                .FirstOrDefault(l => l.LearnerId == learnerId);
        }
    }
}