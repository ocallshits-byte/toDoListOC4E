using toDoListOC4E.Models;
using toDoListOC4E.Services;
using toDoListOC4E.Views;

namespace toDoListOC4E
{
    public partial class MainPage : ContentPage
    {
        private DataService _dataService;
        private bool _isShopViewMode = false;
        private string _viewModeText = "Widok sklepu";

        public string ViewModeText
        {
            get => _viewModeText;
            set
            {
                _viewModeText = value;
                OnPropertyChanged();
            }
        }

        public MainPage()
        {
            InitializeComponent();
            _dataService = new DataService();
            BindingContext = this;
            LoadData();
        }

        private void LoadData()
        {
            CategoriesContainer.Children.Clear();
            var shoppingList = _dataService.GetShoppingList();

            if (_isShopViewMode)
            {
                LoadShopView(shoppingList);
            }
            else
            {
                LoadCategoryView(shoppingList);
            }
        }

        // =========================
        // WIDOK Z KATEGORIAMI
        // =========================
        private void LoadCategoryView(ShoppingList shoppingList)
        {
            foreach (var category in shoppingList.Categories)
            {
                var categoryView = new CategoryView
                {
                    Category = category
                };

                categoryView.CategoryChanged += OnCategoryChanged;
                categoryView.ProductsRequested += OnProductsRequested;
                categoryView.CategoryDeleted += OnCategoryDeleted;
                categoryView.SetProducts(shoppingList.Products);

                CategoriesContainer.Children.Add(categoryView);
            }
        }

        // =========================
        // 🛒 WIDOK SKLEPU
        // - tylko niekupione
        // - BEZ KATEGORII
        // - POSORTOWANE PO KATEGORIACH (niewidocznie)
        // =========================
        private void LoadShopView(ShoppingList shoppingList)
        {
            CategoriesContainer.Children.Clear();

            var productsToShow = shoppingList.Products
                .Where(p => !p.IsPurchased)
                .OrderBy(p => shoppingList.Categories
                    .FirstOrDefault(c => c.Id == p.CategoryId)?.Name ?? "")
                .ThenBy(p => p.Name)
                .ToList();

            foreach (var product in productsToShow)
            {
                var productView = new ProductView
                {
                    Product = product
                };

                productView.ProductChanged += OnProductChanged;
                productView.ProductDeleted += OnProductDeleted;

                CategoriesContainer.Children.Add(productView);
            }
        }

        // =========================
        // PRZEŁĄCZANIE WIDOKU
        // =========================
        private void OnToggleViewMode(object sender, EventArgs e)
        {
            _isShopViewMode = !_isShopViewMode;
            ViewModeText = _isShopViewMode ? "Widok kategorii" : "Widok sklepu";
            LoadData();
        }

        // =========================
        // DODAWANIE KATEGORII
        // =========================
        private void OnAddCategory(object sender, EventArgs e)
        {
            var categoryName = NewCategoryEntry.Text?.Trim();
            if (string.IsNullOrEmpty(categoryName))
                return;

            var category = new Category { Name = categoryName };
            _dataService.AddCategory(category);
            NewCategoryEntry.Text = string.Empty;
            LoadData();
        }

        // =========================
        // DODAWANIE PRODUKTU
        // =========================
        private async void OnShowAddProductDialog(object sender, EventArgs e)
        {
            var shoppingList = _dataService.GetShoppingList();
            if (shoppingList.Categories.Count == 0)
            {
                await DisplayAlert("Błąd", "Najpierw dodaj kategorię", "OK");
                return;
            }

            var categoryNames = shoppingList.Categories.Select(c => c.Name).ToArray();
            var categoryName = await DisplayActionSheet(
                "Wybierz kategorię",
                "Anuluj",
                null,
                categoryNames);

            if (string.IsNullOrEmpty(categoryName) || categoryName == "Anuluj")
                return;

            var category = shoppingList.Categories.FirstOrDefault(c => c.Name == categoryName);
            if (category == null)
                return;

            var productName = await DisplayPromptAsync(
                "Nowy produkt",
                "Podaj nazwę produktu",
                "Dodaj",
                "Anuluj",
                "Nazwa produktu");

            if (string.IsNullOrEmpty(productName))
                return;

            var isOptional = await DisplayAlert(
                "Produkt opcjonalny",
                "Czy ten produkt jest opcjonalny?",
                "Tak",
                "Nie");

            var product = new Product
            {
                Name = productName,
                CategoryId = category.Id,
                IsOptional = isOptional
            };

            _dataService.AddProduct(product);
            LoadData();
        }

        // =========================
        // ZDARZENIA
        // =========================
        private void OnCategoryChanged(object? sender, Category category)
        {
            _dataService.UpdateCategory(category);
            LoadData();
        }

        private void OnCategoryDeleted(object? sender, string categoryId)
        {
            _dataService.DeleteCategory(categoryId);
            LoadData();
        }

        private void OnProductChanged(object? sender, Product product)
        {
            _dataService.UpdateProduct(product);

            if (_isShopViewMode)
            {
                // produkt znika ze sklepu po zaznaczeniu
                LoadData();
            }
            else
            {
                RefreshAllCategories();
            }
        }

        private void OnProductDeleted(object? sender, string productId)
        {
            _dataService.DeleteProduct(productId);

            if (_isShopViewMode)
            {
                LoadData();
            }
            else
            {
                RefreshAllCategories();
            }
        }

        private void OnProductsRequested(object? sender, List<Product> products)
        {
            RefreshAllCategories();
        }

        private void RefreshAllCategories()
        {
            var shoppingList = _dataService.GetShoppingList();

            foreach (var child in CategoriesContainer.Children)
            {
                if (child is CategoryView categoryView)
                {
                    categoryView.SetProducts(shoppingList.Products);
                }
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadData();
        }
    }
}
