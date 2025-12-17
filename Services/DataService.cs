using System.Xml.Linq;
using toDoListOC4E.Models;

namespace toDoListOC4E.Services
{
    public class DataService
    {
        private readonly string _filePath;
        private ShoppingList _shoppingList;

        public DataService()
        {
            _filePath = Path.Combine(FileSystem.AppDataDirectory, "shoppinglist.xml");
            _shoppingList = new ShoppingList();
            LoadData();
        }

        public ShoppingList GetShoppingList() => _shoppingList;

        public void SaveData()
        {
            var doc = new XDocument(
                new XElement("ShoppingList",
                    new XElement("Categories",
                        _shoppingList.Categories.Select(c => new XElement("Category",
                            new XAttribute("Id", c.Id),
                            new XAttribute("Name", c.Name),
                            new XAttribute("IsExpanded", c.IsExpanded)
                        ))
                    ),
                    new XElement("Products",
                        _shoppingList.Products.Select(p => new XElement("Product",
                            new XAttribute("Id", p.Id),
                            new XAttribute("Name", p.Name),
                            new XAttribute("Unit", p.Unit),
                            new XAttribute("Quantity", p.Quantity),
                            new XAttribute("IsPurchased", p.IsPurchased),
                            new XAttribute("IsOptional", p.IsOptional),
                            new XAttribute("CategoryId", p.CategoryId)
                        ))
                    )
                )
            );

            doc.Save(_filePath);
        }

        public void LoadData()
        {
            if (!File.Exists(_filePath))
            {
                InitializeDefaultData();
                SaveData();
                return;
            }

            var doc = XDocument.Load(_filePath);
            var root = doc.Element("ShoppingList");

            if (root == null) return;

            _shoppingList.Categories = root.Element("Categories")?
                .Elements("Category")
                .Select(c => new Category
                {
                    Id = c.Attribute("Id")?.Value ?? Guid.NewGuid().ToString(),
                    Name = c.Attribute("Name")?.Value ?? "",
                    IsExpanded = bool.Parse(c.Attribute("IsExpanded")?.Value ?? "true")
                }).ToList() ?? new List<Category>();

            _shoppingList.Products = root.Element("Products")?
                .Elements("Product")
                .Select(p => new Product
                {
                    Id = p.Attribute("Id")?.Value ?? Guid.NewGuid().ToString(),
                    Name = p.Attribute("Name")?.Value ?? "",
                    Unit = p.Attribute("Unit")?.Value ?? "szt.",
                    Quantity = int.Parse(p.Attribute("Quantity")?.Value ?? "1"),
                    IsPurchased = bool.Parse(p.Attribute("IsPurchased")?.Value ?? "false"),
                    IsOptional = bool.Parse(p.Attribute("IsOptional")?.Value ?? "false"),
                    CategoryId = p.Attribute("CategoryId")?.Value ?? ""
                }).ToList() ?? new List<Product>();

            if (_shoppingList.Categories.Count == 0)
            {
                InitializeDefaultData();
                SaveData();
            }
        }

        private void InitializeDefaultData()
        {
            var categories = new List<Category>
            {
                new Category { Name = "Nabiał", IsExpanded = true },
                new Category { Name = "Warzywa", IsExpanded = true },
                new Category { Name = "Owoce", IsExpanded = true },
                new Category { Name = "Mięso", IsExpanded = true },
                new Category { Name = "Pieczywo", IsExpanded = true }
            };

            _shoppingList.Categories = categories;
            _shoppingList.Products = new List<Product>();
        }

        public void AddCategory(Category category)
        {
            _shoppingList.Categories.Add(category);
            SaveData();
        }

        public void AddProduct(Product product)
        {
            _shoppingList.Products.Add(product);
            SaveData();
        }

        public void UpdateProduct(Product product)
        {
            var index = _shoppingList.Products.FindIndex(p => p.Id == product.Id);
            if (index >= 0)
            {
                _shoppingList.Products[index] = product;
                SaveData();
            }
        }

        public void DeleteProduct(string productId)
        {
            _shoppingList.Products.RemoveAll(p => p.Id == productId);
            SaveData();
        }

        public void UpdateCategory(Category category)
        {
            var index = _shoppingList.Categories.FindIndex(c => c.Id == category.Id);
            if (index >= 0)
            {
                _shoppingList.Categories[index] = category;
                SaveData();
            }
        }

        public void DeleteCategory(string categoryId)
        {
            _shoppingList.Categories.RemoveAll(c => c.Id == categoryId);
            _shoppingList.Products.RemoveAll(p => p.CategoryId == categoryId);
            SaveData();
        }
    }
}

