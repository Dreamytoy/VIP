using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VIP
{
    /// <summary>
    /// Логика взаимодействия для Add_Request.xaml
    /// </summary>
    public partial class Add_Request : Page
    {
        public Add_Request()
        {
            InitializeComponent();
            var db = new VIPEntities2();// Создаём новый контекс
                var partners = db.Partners.ToList();
                var products = db.Products.ToList();
                cmbPartnerName.ItemsSource = partners;
                cmbProduct.ItemsSource = products;
            
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbPartnerName.SelectedItem == null)
                {
                    MessageBox.Show("Выберите партнера!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (cmbProduct.SelectedItem == null)
                {
                    MessageBox.Show("Выберите продукт!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtQuantity.Text) || !int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Введите корректное количество!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var db = Helper.GetContext();

                var selectedPartner = (Partners)cmbPartnerName.SelectedItem;
                var selectedProduct = (Products)cmbProduct.SelectedItem;
                var newRequest = new Partner_products_request
                {
                    ID_Product = selectedProduct.ID_Product,
                    ID_Partners = selectedPartner.ID_Partners,
                    Number_of_Products = quantity
                };
                db.Partner_products_request.Add(newRequest);
                db.SaveChanges();

                MessageBox.Show("Заявка успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.Navigate(new Partner_Requests());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
