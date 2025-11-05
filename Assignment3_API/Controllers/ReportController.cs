using Assignment3_Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment3_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IRepository _repository;
        private readonly AppDbContext _context;

        public ReportController(IRepository repository, AppDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        [HttpGet("products-report")]
        public async Task<IActionResult> GetProductsReport()
        {
            var brandCounts = await _context.Products
                .GroupBy(p => p.Brand.Name)
                .Select(g => new
                {
                    Brand = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            var productTypeCounts = await _context.Products
                .GroupBy(p => p.ProductType.Name)
                .Select(g => new
                {
                    ProductType = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return Ok(new { brandCounts, productTypeCounts });
        }
    }
}
