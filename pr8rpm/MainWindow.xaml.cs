using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace pr8rpm
{
    public partial class MainWindow : Window
    {
       
        public struct Runner//структура
        {
            public string Name { get; set; }
            public int Number { get; set; }
            public double Result { get; set; }
        }

        
        List<Runner> runners = new List<Runner>();// Список участников

        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void btnAdd_Click(object sender, RoutedEventArgs e)//добавить
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                    throw new Exception("Введите ФИО участника!");

                if (!int.TryParse(txtNumber.Text, out int number) || number <= 0)
                    throw new Exception("Номер должен быть положительным числом!");

                if (!double.TryParse(txtResult.Text, out double result) || result <= 0)
                    throw new Exception("Результат должен быть положительным числом!");

                if (runners.Count >= 8)
                {
                    MessageBox.Show("Достигнуто максимальное количество участников (8).");
                    return;
                }

                Runner r = new Runner
                {
                    Name = txtName.Text,
                    Number = number,
                    Result = result
                };

                runners.Add(r);

                RefreshTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        
        void RefreshTable()//обновление таблицы
        {
            dataGrid.ItemsSource = null;
            dataGrid.ItemsSource = runners;

            if (runners.Count > 0)
            {
                double avg = 0;
                foreach (var r in runners)
                    avg += r.Result;

                avg /= runners.Count;

                lblAverage.Content = $"Средний результат: {avg:0.00} сек";
            }
        }

       
        private void btnClear_Click(object sender, RoutedEventArgs e)//очистить
        {
            txtNumber.Clear();
           txtName.Clear();
            txtResult.Clear();


        }

        
        private void btnAbout_Click(object sender, RoutedEventArgs e)//о программе
        {
            MessageBox.Show(
                "Практическая работа №8" +
                "Вариант №3 — Участники забега" +
                "Барсуков Илья",
                "О программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        
        private void btnExit_Click(object sender, RoutedEventArgs e)//выход
        {
            Close();
        }
    }
}