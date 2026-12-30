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

namespace WpfApp1
{

    public partial class MainWindow : Window
    {
        static public string Password = String.Empty;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void GeneratePassword(object sender, RoutedEventArgs e)
        {
            string SmallLetters = "abcdefghijklmnopqrstuvwxyz";
            string CapitalLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string Numbers = "0123456789";
            string SpecialCharacters = "!@#$%^&*()_+-=";
            
            Password = string.Empty;
            int length = int.Parse(LengthInput.Text);
            Random random = new Random();
            if (IfLetters.IsChecked == true)
            {
                Password += CapitalLetters[random.Next(0, CapitalLetters.Length)];
                length--;
            }
            if (IfDigits.IsChecked == true)
            {
                Password += Numbers[random.Next(0, Numbers.Length)];
                length--;
            }
            if (IfSymbols.IsChecked == true)
            {
                Password += SpecialCharacters[random.Next(0, SpecialCharacters.Length)];
                length--;
            }

            for (int i = 0; i < length; i++)
            {
                Password += SmallLetters[random.Next(0, SmallLetters.Length)];
            }

            MessageBox.Show("hasło " + Password);
        }

        private void AddWorker(object sender, RoutedEventArgs e)
        {
            string name = NameInput.Text;
            string surname = SurnameInput.Text;
            string position = PositionInput.Text;

            MessageBox.Show($"Dane pracownika: {name} {surname} {position} Hasło: {Password}");
        }
    }
}