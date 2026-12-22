using MyProject.Application.ExternalApi;

namespace MyProject.Application
{
    public interface IDummyJsonProductRepository
    {
        Task<List<DummyJsonProduct>> GetAllAsync();

        Task<DummyJsonProduct?> GetByIdAsync(int id);
    }
}


