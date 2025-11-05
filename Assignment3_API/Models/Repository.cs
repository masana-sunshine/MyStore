using Microsoft.EntityFrameworkCore;

namespace Assignment3_Backend.Models
{
    public class Repository:IRepository
    {
        private readonly AppDbContext _appDbContext;

        public Repository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void Add<T>(T entity) where T : class
        {
            _appDbContext.Add(entity);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync() > 0;
        }

        public async Task<List<Product>> GetAllProductsAsync(bool includeRelatedEntities)
        {
            var query = _appDbContext.Products.AsQueryable();

            if (includeRelatedEntities)
            {
                query = query.Include(p => p.Brand)
                             .Include(p => p.ProductType);
            }

            return await query.ToListAsync();
        }
    }
}
