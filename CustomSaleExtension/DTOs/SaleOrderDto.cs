namespace CustomSaleExtension.DTOs
{
    public class SaleOrderDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int PartnerId { get; set; }
        public string PartnerName { get; set; } = string.Empty;
        public decimal AmountTotal { get; set; }
        public string? DeliveryNote { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderLineDto> OrderLines { get; set; } = new List<OrderLineDto>();
    }

    public class CreateSaleOrderDto
    {
        public string Name { get; set; } = string.Empty;
        public int PartnerId { get; set; }
        public List<CreateOrderLineDto> OrderLines { get; set; } = new List<CreateOrderLineDto>();
    }

    public class OrderLineDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class CreateOrderLineDto
    {
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class CreditNoteRequest
    {
        public int SaleOrderId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class UpdateSettingsDto
    {
        public int ReturnDaysLimit { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}
