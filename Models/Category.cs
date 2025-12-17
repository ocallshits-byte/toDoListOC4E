namespace toDoListOC4E.Models
{
    public class Category
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public bool IsExpanded { get; set; } = true;
    }
}

