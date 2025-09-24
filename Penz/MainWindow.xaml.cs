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

namespace Penz
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    
    private void Atvaltas_Click(object sender, RoutedEventArgs e)
        {
            double arfolyam = 0;

            if (double.TryParse(beviteliMezo.Text, out double osszeg))
            {
                var kivalasztottElem = valutaValaszto.SelectedItem as ComboBoxItem;
                if (kivalasztottElem != null)
                {
                    string valuta = kivalasztottElem.Content.ToString();

                    if (valuta == "EUR") arfolyam = 390;
                    else if (valuta == "USD") arfolyam = 330;
                    else if (valuta == "GBP") arfolyam = 445;

                    double eredmeny;

                    if (forditvaCheckbox.IsChecked == true)
                    {
                        eredmeny = osszeg * arfolyam;
                        eredmenySzoveg.Text = $"{osszeg} {valuta} = {eredmeny} Ft";
                    }
                    else
                    {
                        eredmeny = osszeg / arfolyam;
                        eredmenySzoveg.Text = $"{osszeg} Ft = {eredmeny:F2} {valuta}";
                    }
                }
                else
                {
                    eredmenySzoveg.Text = "Válassz pénzt!";
                }
            }
            else
            {
                eredmenySzoveg.Text = "Nemjo, adj meg számokat!";
            }
        }

        private void Torles_Click(object sender, RoutedEventArgs e)
        {
            beviteliMezo.Text = "";
            eredmenySzoveg.Text = "";
            forditvaCheckbox.IsChecked = false;
        }
    }
}