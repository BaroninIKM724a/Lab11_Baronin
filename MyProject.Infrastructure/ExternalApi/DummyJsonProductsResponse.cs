using MyProject.Application.ExternalApi;

namespace MyProject.Infrastructure.ExternalApi
{
    public class DummyJsonProductsResponse
    {
        public List<DummyJsonProduct> Products { get; set; } = new();

        public int Total { get; set; }

        public int Skip { get; set; }

        public int Limit { get; set; }
    }
}



