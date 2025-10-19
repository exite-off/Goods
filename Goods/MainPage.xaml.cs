using Goods.Models;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Goods
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<Good> goods;

        public MainPage()
        {
            InitializeComponent();
            goods = new ObservableCollection<Good>();
            InitializeWithSampleData();
            UpdateGrid();
        }

        private void InitializeWithSampleData()
        {
            goods.Add(new Product
            {
                Name = "Вишня",
                Price = 135.50m,
                OriginCountry = "Україна",
                ReleaseDate = new DateTime(2025, 10, 17),
                Description = "Привезена із Півдня",
                ExpiritaionDate = new DateTime(2025, 10, 27),
                Amount = 5,
                Unit = "кг"
            });
            goods.Add(new Book
            {
                Name = "Тореадори з Васюківки",
                Price = 300.00m,
                OriginCountry = "Україна",
                ReleaseDate = new DateTime(2024, 1, 15),
                Description = "Захоплива пригода двох сміливих хлопців",
                PageCount = 544,
                Publisher = "А-БА-БА-ГА-ЛА-МА-ГА",
                Authors = new List<string> { "Всеволод Нестайко" }
            });
        }

        private void UpdateGrid()
        {
            productsGrid.Clear();
            productsGrid.RowDefinitions.Clear();

            productsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            productsGrid.Add(new Label { Text = "Індекс", FontAttributes = FontAttributes.Bold }, 0, 0);
            productsGrid.Add(new Label { Text = "Назва", FontAttributes = FontAttributes.Bold }, 1, 0);
            productsGrid.Add(new Label { Text = "Тип", FontAttributes = FontAttributes.Bold }, 2, 0);
            productsGrid.Add(new Label { Text = "Ціна", FontAttributes = FontAttributes.Bold }, 3, 0);

            for (int i = 0; i < goods.Count; i++)
            {
                productsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var item = goods[i];
                var itemType = item is Product ? "Продукт" : "Книга";

                productsGrid.Add(new Label { Text = i.ToString(), VerticalTextAlignment = TextAlignment.Center }, 0, i + 1);
                productsGrid.Add(new Label { Text = item.Name, VerticalTextAlignment = TextAlignment.Center }, 1, i + 1);
                productsGrid.Add(new Label { Text = itemType, VerticalTextAlignment = TextAlignment.Center }, 2, i + 1);
                productsGrid.Add(new Label { Text = item.Price.ToString("C", new CultureInfo("uk-UA")), VerticalTextAlignment = TextAlignment.Center }, 3, i + 1);

                var tapBox = new BoxView { Color = Colors.Transparent };
                var tapGesture = new TapGestureRecognizer();
                tapGesture.CommandParameter = i;
                tapGesture.Tapped += OnGridRowTapped;
                tapBox.GestureRecognizers.Add(tapGesture);

                productsGrid.Add(tapBox, 0, i + 1);
                Grid.SetColumnSpan(tapBox, 4);
            }
        }

        private void OnGridRowTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is int index && index >= 0 && index < goods.Count)
            {
                var selectedGood = goods[index];
                DescriptionLabel.Text = selectedGood.GetInfo();
            }
        }

        private void OnAddProductClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProductNameEntry.Text))
            {
                DisplayAlert("Помилка", "Назва є обов'язковим полем.", "OK");
                return;
            }

            if (!decimal.TryParse(ProductPriceEntry.Text, out decimal price) ||
                !double.TryParse(ProductAmountEntry.Text, out double amount))
            {
                DisplayAlert("Помилка", "Будь ласка, введіть коректні числові значення для ціни та кількості.", "OK");
                return;
            }

            var newProduct = new Product
            {
                Name = ProductNameEntry.Text,
                Price = price,
                OriginCountry = ProductCountryEntry.Text,
                Description = ProductDescriptionEntry.Text,
                ReleaseDate = DateTime.Now,
                ExpiritaionDate = ProductExpirationPicker.Date,
                Amount = amount,
                Unit = ProductUnitEntry.Text
            };

            goods.Add(newProduct);
            UpdateGrid();

            ProductNameEntry.Text = string.Empty;
            ProductPriceEntry.Text = string.Empty;
            ProductCountryEntry.Text = string.Empty;
            ProductDescriptionEntry.Text = string.Empty;
            ProductAmountEntry.Text = string.Empty;
            ProductUnitEntry.Text = string.Empty;
        }

        private void OnAddBookClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BookNameEntry.Text) ||
                string.IsNullOrWhiteSpace(BookAuthorsEntry.Text))
            {
                DisplayAlert("Помилка", "Назва та автори є обов'язковими полями.", "OK");
                return;
            }

            if (!decimal.TryParse(BookPriceEntry.Text, out decimal price) ||
                !int.TryParse(BookPagesEntry.Text, out int pages))
            {
                DisplayAlert("Помилка", "Будь ласка, введіть коректні числові значення для ціни та кількості сторінок.", "OK");
                return;
            }

            var newBook = new Book
            {
                Name = BookNameEntry.Text,
                Price = price,
                OriginCountry = BookCountryEntry.Text,
                ReleaseDate = BookPackingDatePicker.Date,
                Description = BookDescriptionEntry.Text,
                PageCount = pages,
                Publisher = BookPublisherEntry.Text,
                Authors = BookAuthorsEntry.Text.Split(',').Select(a => a.Trim()).ToList()
            };

            goods.Add(newBook);
            UpdateGrid();

            BookNameEntry.Text = string.Empty;
            BookPriceEntry.Text = string.Empty;
            BookCountryEntry.Text = string.Empty;
            BookDescriptionEntry.Text = string.Empty;
            BookPagesEntry.Text = string.Empty;
            BookPublisherEntry.Text = string.Empty;
            BookAuthorsEntry.Text = string.Empty;
        }

        private void OnRemoveByIndexClicked(object sender, EventArgs e)
        {
            if (!int.TryParse(RemoveIndexEntry.Text, out int index))
            {
                DisplayAlert("Помилка", "Будь ласка, введіть коректне числове значення індексу.", "OK");
                return;
            }

            if (index >= 0 && index < goods.Count)
            {
                goods.RemoveAt(index);
                UpdateGrid();
                DescriptionLabel.Text = "Оберіть товар зі списку, щоб побачити деталі.";
            }
            else
            {
                DisplayAlert("Помилка", $"Індекс поза діапазоном. Введіть значення від 0 до {goods.Count - 1}.", "OK");
            }
            RemoveIndexEntry.Text = string.Empty;
        }
    }
}