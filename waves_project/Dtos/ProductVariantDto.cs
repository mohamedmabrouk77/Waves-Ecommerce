namespace waves_project.Dtos
{
    public class ProductVariantDto
    {
        public string Color { get; set; }
        public string? Size { get; set; } // المقاس اختياري (يمكن أن يكون null للشنط مثلاً)
        public int Quantity { get; set; }
    }
}
