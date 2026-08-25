using API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly ProductStoreDbContext _context;

        public ApiController(ProductStoreDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách Menu cùng với Categories tương ứng để làm Hover Menu
        [HttpGet("menus-with-categories")]
        public async Task<IActionResult> GetMenusWithCategories()
        {
            var menus = await _context.Menus
                .Select(m => new {
                    Id = m.Id,
                    Name = m.Name,
                    Categories = m.Categories.Select(c => new {
                        Id = c.Id,
                        Name = c.Name
                    }).ToList()
                })
                .ToListAsync();

            return Ok(menus);
        }

        // 2. Lấy sản phẩm theo Category hoặc Tìm kiếm live search theo tên
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts([FromQuery] int? categoryId, [FromQuery] string? query)
        {
            var productsQuery = _context.Products.AsQueryable();

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrEmpty(query))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(query));
            }

            var list = await productsQuery.ToListAsync();
            return Ok(list);
        }

        // 3. Lấy chi tiết sản phẩm khi nhấn vào Icon con mắt
        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetProductDetail(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }
    }
}
