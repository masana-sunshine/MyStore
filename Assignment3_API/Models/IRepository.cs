namespace Assignment3_Backend.Models
{
    public interface IRepository
    {
        Task<bool> SaveChangesAsync();

        Task<List<Product>> GetAllProductsAsync(bool includeRelatedEntities);
        void Add<T>(T entity) where T : class;
    }
}
