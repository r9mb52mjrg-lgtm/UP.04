using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using HelpDesk.Data;
using HelpDesk.Helpers;
using HelpDesk.Models;

namespace HelpDesk.Views
{
    public partial class MainWindow : Window
    {
        private readonly TicketRepository _repo = new TicketRepository();
        private List<Ticket> _tickets = new List<Ticket>();

        public MainWindow()
        {
            InitializeComponent();
            UserInfo.Text = "Пользователь: " + UserSession.CurrentUser.FullName +
                " (" + UserSession.CurrentUser.RoleName + ")";
            DeleteButton.IsEnabled = UserSession.CurrentUser.RoleName == "Администратор";
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _tickets = _repo.GetAll();
                StatusBox.Items.Clear();
                StatusBox.Items.Add("Все");

                foreach (var row in _repo.Lookup("Statuses"))
                {
                    StatusBox.Items.Add(row.Value);
                }

                StatusBox.SelectedIndex = 0;
                RenderRows(_tickets);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заявки из базы.\n" + ex.Message,
                    "HelpDesk", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RenderRows(IEnumerable<Ticket> rows)
        {
            var data = rows.ToList();
            TicketsGrid.ItemsSource = data;
            CountText.Text = "Заявок: " + data.Count;
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            string term = SearchBox.Text.Trim();
            string status = StatusBox.SelectedItem as string;
            var rows = _tickets.Where(ticket =>
                String.IsNullOrEmpty(term) ||
                (ticket.Title + " " + ticket.Description + " " + ticket.Category + " " + ticket.Status)
                    .IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0);

            if (!String.IsNullOrEmpty(status) && status != "Все")
            {
                rows = rows.Where(ticket => ticket.Status == status);
            }

            RenderRows(rows);
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
            StatusBox.SelectedIndex = 0;
            RenderRows(_tickets);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new TicketCreateWindow { Owner = this };
            if (window.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var ticket = TicketsGrid.SelectedItem as Ticket;
            if (ticket == null)
            {
                MessageBox.Show("Сначала выберите заявку.");
                return;
            }

            var window = new TicketEditWindow(ticket) { Owner = this };
            if (window.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var ticket = TicketsGrid.SelectedItem as Ticket;
            if (ticket == null)
            {
                MessageBox.Show("Сначала выберите заявку.");
                return;
            }

            var answer = MessageBox.Show("Удалить заявку №" + ticket.Id + "?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repo.Delete(ticket.Id);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "HelpDesk", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var answer = MessageBox.Show("Выйти из учётной записи?", "HelpDesk",
                MessageBoxButton.YesNo);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            UserSession.CurrentUser = null;
            new LoginWindow().Show();
            Close();
        }
    }
}
