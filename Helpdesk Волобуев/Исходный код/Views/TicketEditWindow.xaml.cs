using System;
using System.Windows;
using HelpDesk.Data;
using HelpDesk.Models;

namespace HelpDesk.Views
{
    public partial class TicketEditWindow : Window
    {
        private readonly Ticket _ticket;
        private readonly TicketRepository _repo = new TicketRepository();

        public TicketEditWindow(Ticket ticket)
        {
            InitializeComponent();
            _ticket = ticket;
            TicketNumber.Text = "Заявка №" + ticket.Id;
            TitleBox.Text = ticket.Title;
            DescriptionBox.Text = ticket.Description;

            try
            {
                CategoryBox.ItemsSource = _repo.Lookup("Categories");
                PriorityBox.ItemsSource = _repo.Lookup("Priorities");
                StatusBox.ItemsSource = _repo.Lookup("Statuses");
                CategoryBox.SelectedValue = ticket.CategoryId;
                PriorityBox.SelectedValue = ticket.PriorityId;
                StatusBox.SelectedValue = ticket.StatusId;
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
                MessageBox.Show("Заполните тему и описание.");
                return;
            }

            if (CategoryBox.SelectedValue == null || PriorityBox.SelectedValue == null ||
                StatusBox.SelectedValue == null)
            {
                MessageBox.Show("Проверьте категорию, приоритет и статус.");
                return;
            }

            try
            {
                _ticket.Title = TitleBox.Text.Trim();
                _ticket.Description = DescriptionBox.Text.Trim();
                _ticket.CategoryId = Convert.ToInt32(CategoryBox.SelectedValue);
                _ticket.PriorityId = Convert.ToInt32(PriorityBox.SelectedValue);
                _ticket.StatusId = Convert.ToInt32(StatusBox.SelectedValue);
                _repo.Update(_ticket);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить заявку. " + ex.Message,
                    "HelpDesk", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
