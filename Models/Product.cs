namespace toDoListOC4E.Models
{
    public class Product
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = "szt.";
        public int Quantity { get; set; } = 1;
        public bool IsPurchased { get; set; } = false;
        public bool IsOptional { get; set; } = false;
        public string CategoryId { get; set; } = string.Empty;
    }
}

