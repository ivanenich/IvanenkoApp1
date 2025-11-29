using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Lope.Data;
using Lope.Models;

namespace Lope.Views
{
    /// <summary>
    /// Окно редактирования/добавления товара
    /// </summary>
    public partial class EditProductWindow : Window
    {
        private Product? existingProduct;
        private string? selectedImagePath;
        private static readonly string ImagesFolder = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "ProductImages");

        public EditProductWindow(Product? product)
        {
            InitializeComponent();
            existingProduct = product;

            // Создаем папку для изображений, если её нет
            if (!Directory.Exists(ImagesFolder))
            {
                Directory.CreateDirectory(ImagesFolder);
            }

            if (product != null)
            {
                titleText.Text = "Редактирование товара";
                Title = "Редактирование товара";
                LoadProductData(product);
            }
            else
            {
                titleText.Text = "Новый товар";
                Title = "Добавление товара";
            }
        }

        private void LoadProductData(Product product)
        {
            nameTextBox.Text = product.Name;
            categoryTextBox.Text = product.Category;
            descriptionTextBox.Text = product.Description;
            manufacturerTextBox.Text = product.Manufacturer;
            supplierTextBox.Text = product.Supplier;
            priceTextBox.Text = product.Price.ToString("F2");
            discountTextBox.Text = product.Discount.ToString("F2");
            stockTextBox.Text = product.StockQuantity.ToString();
            unitTextBox.Text = product.Unit;

            // Загружаем изображение, если оно есть
            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                selectedImagePath = product.ImagePath;
                LoadImagePreview(product.ImagePath);
            }
        }

        /// <summary>
        /// Загружает превью изображения
        /// </summary>
        private void LoadImagePreview(string imagePath)
        {
            try
            {
                string fullPath = imagePath;
                
                // Если путь относительный, добавляем базовый путь
                if (!Path.IsPathRooted(imagePath))
                {
                    fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath.TrimStart('/').Replace('/', '\\'));
                }

                if (File.Exists(fullPath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                    bitmap.EndInit();
                    
                    productImage.Source = bitmap;
                    noImageText.Visibility = Visibility.Collapsed;
                    removeImageButton.Visibility = Visibility.Visible;
                    imagePathText.Text = Path.GetFileName(fullPath);
                }
                else
                {
                    imagePathText.Text = "Файл: " + imagePath;
                }
            }
            catch (Exception)
            {
                imagePathText.Text = "Ошибка загрузки изображения";
            }
        }

        /// <summary>
        /// Выбор изображения
        /// </summary>
        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите изображение товара",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|PNG (*.png)|*.png|Все файлы (*.*)|*.*",
                FilterIndex = 1
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string sourceFile = dialog.FileName;
                    string fileName = $"{Guid.NewGuid()}{Path.GetExtension(sourceFile)}";
                    string destFile = Path.Combine(ImagesFolder, fileName);

                    // Копируем файл в папку приложения
                    File.Copy(sourceFile, destFile, true);

                    selectedImagePath = Path.Combine("ProductImages", fileName);

                    // Показываем превью
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(destFile, UriKind.Absolute);
                    bitmap.EndInit();

                    productImage.Source = bitmap;
                    noImageText.Visibility = Visibility.Collapsed;
                    removeImageButton.Visibility = Visibility.Visible;
                    imagePathText.Text = Path.GetFileName(sourceFile);

                    MessageBox.Show("Изображение загружено!", "Успех", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Удаление изображения
        /// </summary>
        private void RemoveImage_Click(object sender, RoutedEventArgs e)
        {
            selectedImagePath = null;
            productImage.Source = null;
            noImageText.Visibility = Visibility.Visible;
            removeImageButton.Visibility = Visibility.Collapsed;
            imagePathText.Text = "Файл не выбран";
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                nameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(categoryTextBox.Text))
            {
                MessageBox.Show("Введите категорию", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                categoryTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(manufacturerTextBox.Text))
            {
                MessageBox.Show("Введите производителя", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                manufacturerTextBox.Focus();
                return;
            }

            if (!decimal.TryParse(priceTextBox.Text.Replace(',', '.'), 
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, 
                out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                priceTextBox.Focus();
                return;
            }

            if (!decimal.TryParse(discountTextBox.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                discountTextBox.Focus();
                return;
            }

            if (!int.TryParse(stockTextBox.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Введите корректное количество на складе", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                stockTextBox.Focus();
                return;
            }

            try
            {
                using var context = new ShoeStoreContext();

                Product product;
                if (existingProduct != null)
                {
                    product = context.Products.Find(existingProduct.Id)!;
                }
                else
                {
                    product = new Product();
                    context.Products.Add(product);
                }

                product.Name = nameTextBox.Text.Trim();
                product.Category = categoryTextBox.Text.Trim();
                product.Description = descriptionTextBox.Text.Trim();
                product.Manufacturer = manufacturerTextBox.Text.Trim();
                product.Supplier = supplierTextBox.Text.Trim();
                product.Price = price;
                product.Discount = discount;
                product.StockQuantity = stock;
                product.Unit = string.IsNullOrWhiteSpace(unitTextBox.Text) ? "пар" : unitTextBox.Text.Trim();
                product.ImagePath = selectedImagePath ?? string.Empty;

                context.SaveChanges();

                MessageBox.Show(existingProduct != null ? "Товар обновлен" : "Товар добавлен",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
