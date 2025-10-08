using System.IO;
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

namespace doga
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
		private List<Dolgozok> dolgozok = new List<Dolgozok>();
		public MainWindow()
        {
            InitializeComponent();

			cmBox_beosztas.Items.Add("Fejlesztő");
			cmBox_beosztas.Items.Add("Projektvezető");
			cmBox_beosztas.Items.Add("Tesztelő");
			cmBox_beosztas.Items.Add("Rendszergazda");
			cmBox_beosztas.Items.Add("HR munkatárs");
			cmBox_beosztas.Items.Add("Marketinges");


			string adatok = "dolgozok.txt";
            var sorok = File.ReadAllLines(adatok);

			//chat gpt kommentek: adatszerkezetbe adatok elhelyezése (+ellenőrzés)
			for (int i = 1; i < sorok.Length; i++)
            {
                string[] mezok = sorok[i].Split(';');

				var d = new Dolgozok(
                    mezok[0],
                    mezok[1],
                    mezok[2],
                    mezok[3],
                    int.Parse(mezok[4]),
                    mezok[5]
                    );

				dolgozok.Add(d);
            }  

            // CSAK nevek betevése a listboxba
           lbox_nev.ItemsSource = dolgozok;
           lbox_nev.DisplayMemberPath = "Name";

        }
        // kiválasztott dolgozó adatainak megjelenítései:
		private void lbox_nev_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
            if (lbox_nev.SelectedItem is Dolgozok kivalasztott)
            {
				lblNev.Content = $"Név: {kivalasztott.Name}";
				lblBeosztas.Content = $"Beosztás: {kivalasztott.Beosztas}";
				lblEmail.Content = $"Email: {kivalasztott.Email}";
				lblTelefon.Content = $"Telefonszám: {kivalasztott.Telefonszam}";
				lblFizetes.Content = $"Fizetés: {kivalasztott.Fizetes} Ft";
				lblNem.Content = $"Nem: {kivalasztott.Nem}";
			}
		}

		private void btn_adatfel_Click(object sender, RoutedEventArgs e)
		{
           

            string nev = txtBox_name.Text;
            string beosztas = cmBox_beosztas.Text;
            string email = txtBox_Email.Text;
            string telefonszam = txtBox_telefonszam.Text;
            string fizetes_str = txtBox_fizetes.Text;
            string nem = rdBtn_ferfi.IsChecked == true ? "férfi" : "nő";

            // ellenőrzés, hogy minden mező ki legyen töltve:
            if (string.IsNullOrWhiteSpace(nev) || string.IsNullOrWhiteSpace(beosztas) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(telefonszam) || string.IsNullOrWhiteSpace(fizetes_str))
            {
                MessageBox.Show("Kérlek, tölts ki minden mezőt!");
                return;
            }

            if (!int.TryParse(fizetes_str, out int fizetes))
            {
				MessageBox.Show("Kérlek, fizetés mezőbe számot adj meg!");
				return;
			}

            var ujDolgozo = new Dolgozok(nev, beosztas, email, telefonszam, fizetes, nem);
            dolgozok.Add(ujDolgozo);

            lbox_nev.Items.Refresh();

            MessageBox.Show($"{nev} sikeresen hozzáadva!");

		}
	}
}