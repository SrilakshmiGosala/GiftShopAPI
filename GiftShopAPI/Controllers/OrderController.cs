using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GiftShopAPI.Models;
using GiftShopAPI.DTO;

namespace GiftShopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly GiftShopContext _context;

        public OrdersController(GiftShopContext context)
        {
            _context = context;
        }

        // ✅ GET: api/Orders  (All orders)
        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .Select(o => new
                {
                    o.Id,
                    o.CustomerName,
                    o.OrderDate,
                    o.TotalAmount,
                    Items = o.OrderItems.Select(i => new
                    {
                        i.ProductId,
                        ProductName = i.Product.Name,
                        i.Quantity,
                        i.Price
                    })
                })
                .ToList();

            return Ok(orders);
        }

        // ✅ GET: api/Orders/1  (Single order)
        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .Where(o => o.Id == id)
                .Select(o => new
                {
                    o.Id,
                    o.CustomerName,
                    o.OrderDate,
                    o.TotalAmount,
                    Items = o.OrderItems.Select(i => new
                    {
                        i.ProductId,
                        ProductName = i.Product.Name,
                        i.Quantity,
                        i.Price
                    })
                })
                .FirstOrDefault();

            if (order == null)
                return NotFound("Order not found");

            return Ok(order);
        }

        // ✅ POST: api/Orders  (Create order)
        [HttpPost]
        public IActionResult CreateOrder(OrderCreateDto dto)
        {
            var order = new Order
            {
                CustomerName = dto.CustomerName,
                OrderDate = DateTime.Now,
                OrderItems = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var item in dto.Items)
            {
                var product = _context.Products.Find(item.ProductId);
                if (product == null)
                    return NotFound($"Product {item.ProductId} not found");

                if (product.Stock < item.Quantity)
                    return BadRequest("Not enough stock");

                product.Stock -= item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price
                });

                total += product.Price * item.Quantity;
            }

            order.TotalAmount = total;

            _context.Orders.Add(order);
            _context.SaveChanges();

            return Ok(order);
        }

        // ✅ PUT: api/Orders/1  (Update customer name)
        [HttpPut("{id}")]
        public IActionResult UpdateCustomerName(int id, [FromBody] string customerName)
        {
            var order = _context.Orders.Find(id);
            if (order == null)
                return NotFound("Order not found");

            order.CustomerName = customerName;
            _context.SaveChanges();

            return Ok(order);
        }

        // ✅ DELETE: api/Orders/1
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound("Order not found");

            // 🔁 restore stock
            foreach (var item in order.OrderItems)
            {
                var product = _context.Products.Find(item.ProductId);
                if (product != null)
                    product.Stock += item.Quantity;
            }

            _context.Orders.Remove(order);
            _context.SaveChanges();

            return Ok("Order deleted successfully");
        }
    }
}