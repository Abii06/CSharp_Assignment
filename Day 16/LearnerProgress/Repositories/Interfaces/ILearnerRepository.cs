
using LearnerProgress.Entities;

namespace LearnerProgress.Repositories.Interfaces
{
    public interface ILearnerRepository
    {
        void AddLearner(Learner learner);
        void UpdateLearner(Learner learner);
        void DeleteLearner(int learnerId);
        List<Learner> GetAllLearners();
        Learner? GetLearnerById(int learnerId);
    }
}
