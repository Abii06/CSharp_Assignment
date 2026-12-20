using LearnerProgress.Entities;

namespace LearnerProgress.Services.Interfaces
{
    public interface ILearnerService
    {
        void AddLearner(Learner learner);
        void UpdateLearner(Learner learner);
        void DeleteLearner(int learnerId);
        List<Learner> GetAllLearners();
        Learner? GetLearnerById(int learnerId);
    }
}