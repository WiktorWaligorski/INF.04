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
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CheckPrice(object sender, RoutedEventArgs e)
        {
            if (PostcardRadio.IsChecked == true) 
            {
                PriceTextBlock.Text = "Cena: 1 zł";
                TypeImage.Source = new BitmapImage(new Uri("src/pocztowka.png", UriKind.Relative));
            }
            else if (LetterRadio.IsChecked == true)
            {
                PriceTextBlock.Text = "Cena: 1,5 zł";
                TypeImage.Source = new BitmapImage(new Uri("src/list.png", UriKind.Relative));
            }
            else if (PackageRadio.IsChecked == true)
            {
                PriceTextBlock.Text = "Cena: 10 zł";
                TypeImage.Source = new BitmapImage(new Uri("src/paczka.png", UriKind.Relative));
            }
        }

        private void Confirm(object sender, RoutedEventArgs e)
        {
            string PostalCode = PostalCodeTextBox.Text;
            if (PostalCode.Length != 5)
            {
                MessageBox.Show("Nieprawidłowa liczba cyfr w kodzie pocztowym");
                return;
            }
            else if (!int.TryParse(PostalCode, out _))
            {
                MessageBox.Show("Kod pocztowy powinien składać się z samych cyfr");
                return;
            }
            else
            {
                MessageBox.Show("Dane przesyłki zostały wprowadzone");
            }
        }
    }


}