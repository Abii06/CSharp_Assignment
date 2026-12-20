using LearnerProgress.Entities;
using LearnerProgress.Repositories.Interfaces;
using LearnerProgress.Services.Interfaces;

namespace LearnerProgress.Services.Implementations
{
    public class LearnerService : ILearnerService
    {
        private readonly ILearnerRepository _repository;

        public LearnerService(ILearnerRepository repository)
        {
            _repository = repository;
        }

        public void AddLearner(Learner learner)
        {
            _repository.AddLearner(learner);
        }

        public void UpdateLearner(Learner learner)
        {
            _repository.UpdateLearner(learner);
        }

        public void DeleteLearner(int learnerId)
        {
            _repository.DeleteLearner(learnerId);
        }

        public List<Learner> GetAllLearners()
        {
            return _repository.GetAllLearners();
        }

        public Learner? GetLearnerById(int learnerId)
        {
            return _repository.GetLearnerById(learnerId);
        }
    }
}