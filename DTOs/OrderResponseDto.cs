using System;

namespace ProjectNamespace.DTOs
{
    public class OrderResponseDto
    {
        public Guid Id { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
    }
}
