namespace waves_project.Dtos.OrdersDto
{
    public class ItemVariantDto
    {
        public string Color { get; set; } = string.Empty;
        public string? Size { get; set; } // اجعله اختياريًا
        public int Quantity { get; set; }
    }
}