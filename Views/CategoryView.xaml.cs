using toDoListOC4E.Models;

namespace toDoListOC4E.Views
{
    public partial class CategoryView : ContentView
    {
        public static readonly BindableProperty CategoryProperty = BindableProperty.Create(
            nameof(Category), typeof(Category), typeof(CategoryView), null, propertyChanged: OnCategoryChanged);

        public Category Category
        {
            get => (Category)GetValue(CategoryProperty);
            set => SetValue(CategoryProperty, value);
        }

        public static readonly BindableProperty NameProperty = BindableProperty.Create(
            nameof(Name), typeof(string), typeof(CategoryView), string.Empty);

        public string Name
        {
            get => (string)GetValue(NameProperty);
            set => SetValue(NameProperty, value);
        }

        public static readonly BindableProperty IsExpandedProperty = BindableProperty.Create(
            nameof(IsExpanded), typeof(bool), typeof(CategoryView), true, propertyChanged: OnIsExpandedChanged);

        public bool IsExpanded
        {
            get => (bool)GetValue(IsExpandedProperty);
            set => SetValue(IsExpandedProperty, value);
        }

        public static readonly BindableProperty ExpandButtonTextProperty = BindableProperty.Create(
            nameof(ExpandButtonText), typeof(string), typeof(CategoryView), "Zwiń");

        public string ExpandButtonText
        {
            get => (string)GetValue(ExpandButtonTextProperty);
            set => SetValue(ExpandButtonTextProperty, value);
        }

        public event EventHandler<Category>? CategoryChanged;
        public event EventHandler<List<Product>>? ProductsRequested;
        public event EventHandler<string>? CategoryDeleted;

        private List<Product> _products = new List<Product>();

        public CategoryView()
        {
            InitializeComponent();
        }

        private static void OnCategoryChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is CategoryView view && newValue is Category category)
            {
                view.Name = category.Name;
                view.IsExpanded = category.IsExpanded;
            }
        }

        private static void OnIsExpandedChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is CategoryView view)
            {
                view.ExpandButtonText = (bool)newValue ? "Zwiń" : "Rozwiń";
            }
        }

        private void OnToggleExpand(object sender, EventArgs e)
        {
            if (Category != null)
            {
                Category.IsExpanded = !Category.IsExpanded;
                IsExpanded = Category.IsExpanded;
                CategoryChanged?.Invoke(this, Category);
            }
        }

        public void SetProducts(List<Product> products)
        {
            _products = products;
            UpdateProductsDisplay();
        }

        private void UpdateProductsDisplay()
        {
            ProductsContainer.Children.Clear();

            var sortedProducts = _products
                .Where(p => p.CategoryId == Category?.Id)
                .OrderBy(p => p.IsPurchased ? 1 : 0)
                .ThenBy(p => p.Name)
                .ToList();

            foreach (var product in sortedProducts)
            {
                var productView = new ProductView
                {
                    Product = product
                };
                productView.ProductChanged += OnProductChanged;
                productView.ProductDeleted += OnProductDeleted;
                ProductsContainer.Children.Add(productView);
            }
        }

        private void OnProductChanged(object? sender, Product product)
        {
            UpdateProductsDisplay();
            ProductsRequested?.Invoke(this, _products);
        }

        private void OnProductDeleted(object? sender, string productId)
        {
            UpdateProductsDisplay();
            ProductsRequested?.Invoke(this, _products);
        }

        private void OnDeleteCategory(object sender, EventArgs e)
        {
            if (Category != null)
            {
                CategoryDeleted?.Invoke(this, Category.Id);
            }
        }
    }
}

