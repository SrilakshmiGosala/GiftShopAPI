using GiftShopAPI.DTO;
using GiftShopAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace GiftShopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly GiftShopContext _context;

        public ProductsController(GiftShopContext context)
        {
            _context = context;
        }

        // ✅ GET: api/Products  (All products)
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _context.Products.ToList();
            return Ok(products);
        }

        // ✅ GET: api/Products/1  (Single product)
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }

        // ✅ POST: api/Products  (Create product)
        [HttpPost]
        public IActionResult CreateProduct(ProductCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = new Product
            {
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                Stock = dto.Stock
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return Ok(product);
        }

        // ✅ PUT: api/Products/1  (Update product)
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, ProductUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound("Product not found");

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Stock = dto.Stock;

            _context.SaveChanges();
            return Ok(product);
        }

        // ✅ DELETE: api/Products/1
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound("Product not found");

            _context.Products.Remove(product);
            _context.SaveChanges();

            return Ok("Product deleted successfully");
        }
    }
}