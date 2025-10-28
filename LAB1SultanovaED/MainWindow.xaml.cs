using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace LAB1SultanovaED

{
    public partial class MainWindow : Window
    {
        public  Work WorkS { get; set; }

        private static readonly Regex regexDigits = new Regex("^[0-9]+$");
        private static readonly Regex regexPrice = new Regex(@"^[0-9]*(?:[.,][0-9]*)?$");
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnVichislit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = TxtTovar.Text;
                if (!decimal.TryParse(TxtCenaRub.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal priceRub))
                {
                    MessageBox.Show("Введите корректную цену!");
                    return;
                }
                string manufacturer = TxtIzgot.Text;

                WorkS = new Work(name, priceRub, manufacturer);

                decimal cenaEur = WorkS.RubToEur();
                LblCenaEur.Text = cenaEur.ToString("0.00", CultureInfo.InvariantCulture) + " €";

                if (name.IndexOf("Samsung", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    decimal procent = 10;
                    decimal newCena = Math.Round(cenaEur * (1 + procent / 100m), 2);
                    LblCenaEur.Text = newCena.ToString("0.00", CultureInfo.InvariantCulture) + " €";


                    DateTime currentDate = DateTime.Now;
                    string dateWithoutTime = currentDate.ToString("yyyy-MM-dd");
                    TxtZurnal.AppendText($"[{dateWithoutTime}] {name}: цена {cenaEur} € увеличена на {procent}% = {newCena} €\n");
                }
                else
                {

                    DateTime currentDate = DateTime.Now;
                    string dateWithoutTime = currentDate.ToString("yyyy-MM-dd");
                    TxtZurnal.AppendText($"[{dateWithoutTime}] {WorkS.GetInfo()}\n");
                }

                TxtZurnal.ScrollToEnd();
            }
            catch
            {
                MessageBox.Show("Ошибка при обработке данных!");
            }
        }

        private void TxtTovar_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (regexDigits.IsMatch(e.Text))
            {
                string newText = TxtTovar.Text.Insert(TxtTovar.CaretIndex, e.Text);
                if (regexDigits.IsMatch(newText))
                {
                    e.Handled = true;
                }
            }
        }

        private void TxtTovar_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                string newText = TxtTovar.Text + " ";
                if (regexDigits.IsMatch(newText))
                {
                    e.Handled = true;
                }
            }
        }

        private void TxtCenaRub_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string newText = TxtCenaRub.Text.Insert(TxtCenaRub.CaretIndex, e.Text);
            if (!regexPrice.IsMatch(newText))
            {
                e.Handled = true;
            }
        }

        private void TxtCenaRub_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Subtract || e.Key == Key.OemMinus)
            {
                e.Handled = true;
            }
        }
    }
}
