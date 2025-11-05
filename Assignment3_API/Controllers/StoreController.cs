using Assignment3_Backend.Models;
using Assignment3_Backend.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Assignment3_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreController : ControllerBase
    {
        private readonly IRepository _repository;
        private readonly AppDbContext _context;

        public StoreController(IRepository repository, AppDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        [HttpPost("addproduct")]
        public async Task<IActionResult> AddProduct(ProductViewModel model)
        {
            var brand = await _context.Brands.FindAsync(model.brand);
            var productType = await _context.ProductTypes.FindAsync(model.producttype);

            if (brand == null || productType == null)
            {
                return BadRequest("Invalid brand or product type");
            }

            var product = new Product
            {
                Price = model.price,
                Name = model.name,
                Description = model.description,
                Brand = brand,
                ProductType = productType,
                Image = model.image
            };

            _repository.Add(product);
            await _repository.SaveChangesAsync();

            return Ok(product);
        }

        [HttpGet("productlisting")]
        public async Task<IActionResult> ProductListing()
        {
            var products = await _repository.GetAllProductsAsync(includeRelatedEntities : true);

            var productViewModels = products.Select(p => new ProductViewModel
            {
                price = p.Price,
                producttype = p.ProductTypeId,
                brand = p.BrandId,
                description = p.Description,
                name = p.Name,
                image = p.Image
            }).ToList();

            return Ok(productViewModels);
        }

    


    [HttpGet("getbrands")]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _context.Brands.ToListAsync();

            return Ok(brands);
        }

        [HttpGet("getproducttypes")]
        public async Task<IActionResult> GetProductTypes()
        {
            var productTypes = await _context.ProductTypes.ToListAsync();

            return Ok(productTypes);
        }
    }
}
