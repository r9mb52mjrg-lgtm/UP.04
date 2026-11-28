using System;
using System.Linq;
using System.Windows;
using HelpDesk.Data;
using HelpDesk.Helpers;

namespace HelpDesk.Views
{
    public partial class TicketCreateWindow : Window
    {
        private readonly TicketRepository _repo = new TicketRepository();

        public TicketCreateWindow()
        {
            InitializeComponent();

            try
            {
                CategoryBox.ItemsSource = _repo.Lookup("Categories");
                PriorityBox.ItemsSource = _repo.Lookup("Priorities");
                var middlePriority = _repo.Lookup("Priorities")
                    .FirstOrDefault(item => item.Value == "Средний");
                PriorityBox.SelectedValue = middlePriority.Key;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить справочники. " + ex.Message);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(TitleBox.Text) ||
                String.IsNullOrWhiteSpace(DescriptionBox.Text))
            {
                MessageBox.Show("Заполните тему и описание заявки.");
                return;
            }

            if (CategoryBox.SelectedValue == null || PriorityBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию и приоритет.");
                return;
            }

            try
            {
                _repo.Add(TitleBox.Text.Trim(), DescriptionBox.Text.Trim(),
                    Convert.ToInt32(CategoryBox.SelectedValue),
                    Convert.ToInt32(PriorityBox.SelectedValue),
                    UserSession.CurrentUser.Id);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заявку. " + ex.Message,
                    "HelpDesk", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
