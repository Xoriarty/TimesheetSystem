using System;
using System.Windows;
using System.Windows.Controls;
using TimesheetSystem.WpfClient.Models;

namespace TimesheetSystem.WpfClient.Views
{
    public partial class AbsenceEditWindow : Window
    {
        // Вот оно, то самое свойство, которого не хватало!
        public AbsenceRequest? CreatedRequest { get; private set; }

        public AbsenceEditWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (TypeComboBox.SelectedItem is not ComboBoxItem selectedType)
            {
                MessageBox.Show("Выберите тип отсутствия!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите даты начала и окончания!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EndDatePicker.SelectedDate < StartDatePicker.SelectedDate)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int typeId = int.Parse(selectedType.Tag?.ToString() ?? "0");

            CreatedRequest = new AbsenceRequest
            {
                AbsenceTypeId = typeId,
                StartDate = DateOnly.FromDateTime(StartDatePicker.SelectedDate.Value), 
                EndDate = DateOnly.FromDateTime(EndDatePicker.SelectedDate.Value),    
                Comment = CommentBox.Text,
                Status = "На согласовании"
            };

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}