namespace waves_project.Dtos.OrdersDto
{
    public class UpdateOrderDto
    {
        public string OrderName { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
    }
}
