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
    /// Логика взаимодействия для Partner_Requests.xaml
    /// </summary>
    public partial class Partner_Requests : Page
    {
        public Partner_Requests()
        {
            InitializeComponent();
            RequestList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Add_Request());
        }

       
        private void PartnersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var sourse = e.OriginalSource as FrameworkElement;
            while (sourse != null && sourse.DataContext != null)
            { 
              sourse = VisualTreeHelper.GetParent(sourse) as FrameworkElement;
            }
            if (sourse != null && sourse.DataContext != null)
            {
                dynamic data = sourse.DataContext;
                int requestId = data.ResquestId;
                NavigationService.Navigate(new Change_Request(requestId));
            }
        }

        private void RequestsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        private void RequestList()
        {
            var context = Helper.GetContext();

            var query = context.Partner_products_request
                .Include("Partners.Type_Partners") // Обратите внимание: у вас было Include("Type_Partners"), но это может быть неверно, т.к. Type_Partners находится внутри Partners
                .Include("Products")
                .Select(pr => new PartnerInfo
                {
                    Id = pr.ID,
                    PartnerTypeName = pr.Partners.Type_Partners.Type_Partners1 + " | " + pr.Partners.Name_Partner,
                    Adress = pr.Partners.Legal_Address,
                    Phone = "+7 " + (pr.Partners.Phone ?? "Не указан"),
                    RatingString = "Рейтинг: " + (pr.Partners.Rating ?? "Не указан")
                }).ToList();

            ProductsList.ItemsSource = query;
        }

        public class PartnerInfo
        {
            public int Id { get; set; }
            public string PartnerTypeName { get; set; }
            public string Adress { get; set; }
            public string Phone { get; set; }
            public string RatingString { get; set; }
        }


        private void ProductList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ProductsList.SelectedItem != null && ProductsList.SelectedItem is PartnerInfo selectedProduct)
            {
                Change_Request editPage = new Change_Request(selectedProduct.Id);
                NavigationService?.Navigate(editPage);
            }
            else
            {
                MessageBox.Show("Ошибка: не удалось выбрать");
            }
        }

        private void ShowMaterialsBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }

}

