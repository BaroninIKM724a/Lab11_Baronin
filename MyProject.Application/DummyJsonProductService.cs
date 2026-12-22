using MyProject.Application.ExternalApi;

namespace MyProject.Application
{
    public class DummyJsonProductService
    {
        private readonly IDummyJsonProductRepository _repository;

        public DummyJsonProductService(
            IDummyJsonProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DummyJsonProduct>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<DummyJsonProduct?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}



