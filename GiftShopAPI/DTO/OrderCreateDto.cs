using System.Collections.Generic;

namespace GiftShopAPI.DTO
{
    public class OrderCreateDto
    {
        public string CustomerName { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}