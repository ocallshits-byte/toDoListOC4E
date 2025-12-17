namespace toDoListOC4E.Models
{
    public class ShoppingList
    {
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Product> Products { get; set; } = new List<Product>();
    }
}

