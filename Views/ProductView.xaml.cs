using toDoListOC4E.Models;

namespace toDoListOC4E.Views
{
    public partial class ProductView : ContentView
    {
        public static readonly BindableProperty ProductProperty = BindableProperty.Create(
            nameof(Product), typeof(Product), typeof(ProductView), null, propertyChanged: OnProductChanged);

        public Product Product
        {
            get => (Product)GetValue(ProductProperty);
            set => SetValue(ProductProperty, value);
        }

        public static readonly BindableProperty NameProperty = BindableProperty.Create(
            nameof(Name), typeof(string), typeof(ProductView), string.Empty);

        public string Name
        {
            get => (string)GetValue(NameProperty);
            set => SetValue(NameProperty, value);
        }

        public static readonly BindableProperty UnitProperty = BindableProperty.Create(
            nameof(Unit), typeof(string), typeof(ProductView), "szt.");

        public string Unit
        {
            get => (string)GetValue(UnitProperty);
            set => SetValue(UnitProperty, value);
        }

        public static readonly BindableProperty QuantityProperty = BindableProperty.Create(
            nameof(Quantity), typeof(int), typeof(ProductView), 1);

        public int Quantity
        {
            get => (int)GetValue(QuantityProperty);
            set => SetValue(QuantityProperty, value);
        }

        public static readonly BindableProperty IsPurchasedProperty = BindableProperty.Create(
            nameof(IsPurchased), typeof(bool), typeof(ProductView), false, propertyChanged: OnIsPurchasedChanged);

        public bool IsPurchased
        {
            get => (bool)GetValue(IsPurchasedProperty);
            set => SetValue(IsPurchasedProperty, value);
        }

        public static readonly BindableProperty IsOptionalProperty = BindableProperty.Create(
            nameof(IsOptional), typeof(bool), typeof(ProductView), false);

        public bool IsOptional
        {
            get => (bool)GetValue(IsOptionalProperty);
            set => SetValue(IsOptionalProperty, value);
        }

        public event EventHandler<Product>? ProductChanged;
        public event EventHandler<string>? ProductDeleted;

        public ProductView()
        {
            InitializeComponent();
        }

        private static void OnProductChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is ProductView view && newValue is Product product)
            {
                view.Name = product.Name;
                view.Unit = product.Unit;
                view.Quantity = product.Quantity;
                view.IsPurchased = product.IsPurchased;
                view.IsOptional = product.IsOptional;
                view.UpdateVisualState();
            }
        }

        private static void OnIsPurchasedChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is ProductView view)
            {
                view.UpdateVisualState();
            }
        }

        private void UpdateVisualState()
        {
            if (IsPurchased)
            {
                this.Opacity = 0.5;
                this.Scale = 0.98;
            }
            else
            {
                this.Opacity = 1.0;
                this.Scale = 1.0;
            }
        }

        private void OnNameChanged(object sender, TextChangedEventArgs e)
        {
            if (Product != null)
            {
                Product.Name = e.NewTextValue;
                ProductChanged?.Invoke(this, Product);
            }
        }

        private void OnQuantityChanged(object sender, TextChangedEventArgs e)
        {
            if (Product != null && int.TryParse(e.NewTextValue, out int qty) && qty > 0)
            {
                Product.Quantity = qty;
                Quantity = qty;
                ProductChanged?.Invoke(this, Product);
            }
        }

        private void OnUnitChanged(object sender, EventArgs e)
        {
            if (Product != null && sender is Picker picker)
            {
                Product.Unit = picker.SelectedItem?.ToString() ?? "szt.";
                ProductChanged?.Invoke(this, Product);
            }
        }

        private void OnIncreaseQuantity(object sender, EventArgs e)
        {
            if (Product != null)
            {
                Product.Quantity++;
                Quantity = Product.Quantity;
                ProductChanged?.Invoke(this, Product);
            }
        }

        private void OnDecreaseQuantity(object sender, EventArgs e)
        {
            if (Product != null && Product.Quantity > 1)
            {
                Product.Quantity--;
                Quantity = Product.Quantity;
                ProductChanged?.Invoke(this, Product);
            }
        }

        private void OnPurchasedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (Product != null)
            {
                Product.IsPurchased = e.Value;
                IsPurchased = e.Value;
                UpdateVisualState();
                ProductChanged?.Invoke(this, Product);
            }
        }

        private void OnDeleteProduct(object sender, EventArgs e)
        {
            if (Product != null)
            {
                ProductDeleted?.Invoke(this, Product.Id);
            }
        }
    }
}

