using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace VIP
{
    public partial class Change_Request : Page
    {
        private int _requestId;
        private Partner_products_request _currentRequest;

        public Change_Request(int requestId)
        {
            InitializeComponent();
            _requestId = requestId;
            LoadRequestData();
        }

        private void LoadRequestData()
        {
            try
            {
                var context = Helper.GetContext();

                // Загружаем текущую заявку
                _currentRequest = context.Partner_products_request
                    .Include("Partners")
                    .Include("Partners.Type_Partners")
                    .Include("Products")
                    .FirstOrDefault(r => r.ID == _requestId);

                if (_currentRequest != null)
                {
                    // Заполняем информацию о партнере (редактируемую)
                    txtPartnerInfo.Text = $"{_currentRequest.Partners.Type_Partners.Type_Partners1} | {_currentRequest.Partners.Name_Partner}";
                    txtAddress.Text = _currentRequest.Partners.Legal_Address;
                    txtPhone.Text = $"+7 {_currentRequest.Partners.Phone}";
                    txtRating.Text = _currentRequest.Partners.Rating;

                    // Загружаем список продуктов в ComboBox
                    var products = context.Products.ToList();
                    cmbProduct.ItemsSource = products;
                    cmbProduct.SelectedValue = _currentRequest.ID_Product;

                    // Заполняем количество
                    txtQuantity.Text = _currentRequest.Number_of_Products.ToString();


                    

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация данных
                if (string.IsNullOrWhiteSpace(txtPartnerInfo.Text))
                {
                    MessageBox.Show("Введите информацию о партнере");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Введите адрес партнера");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Введите телефон партнера");
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Введите корректное количество продукта");
                    return;
                }


               

                var context = Helper.GetContext();

                // Находим заявку для обновления
                var request = context.Partner_products_request.Find(_requestId);
                if (request != null)
                {
                    // Обновляем данные заявки
                    request.ID_Product = (int)cmbProduct.SelectedValue;
                    request.Number_of_Products = quantity;

                    // Обновляем данные партнера (если они изменились)
                    var partner = context.Partners.Find(request.Partners.ID_Partners);
                    if (partner != null)
                    {
                        // Парсим информацию о партнере (формат: "Тип | Название")
                        var partnerInfo = txtPartnerInfo.Text.Split('|');
                        if (partnerInfo.Length >= 2)
                        {
                            // Здесь нужно обновить тип партнера и название
                            // Это зависит от структуры вашей базы данных
                            partner.Name_Partner = partnerInfo[1].Trim();
                        }
                        else
                        {
                            partner.Name_Partner = txtPartnerInfo.Text;
                        }

                        partner.Legal_Address = txtAddress.Text;

                        // Обрабатываем телефон (убираем +7 если есть)
                        var phone = txtPhone.Text.Replace("+7", "").Trim();
                        partner.Phone = phone;

                        partner.Rating = txtRating.Text;
                    }

                    // Сохраняем изменения в базе данных
                    context.SaveChanges();

                    MessageBox.Show("Изменения успешно сохранены в базе данных!");
                    NavigationService.Navigate(new Partner_Requests());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\nПодробности: {ex.InnerException?.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Подтверждение отмены
            var result = MessageBox.Show("Все несохраненные изменения будут потеряны. Продолжить?",
                                       "Подтверждение отмены",
                                       MessageBoxButton.YesNo,
                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                NavigationService.GoBack();
            }
        }

        // Валидация ввода только чисел для количества
        private void TxtQuantity_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
            }
        }

        // Автоматическое форматирование телефона
        private void TxtPhone_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Можно добавить автоматическое форматирование номера телефона
            // Например: +7 (XXX) XXX-XX-XX
        }
    }
}