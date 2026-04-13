using KalkulatorWalutLAB3.Helpers;
using KalkulatorWalutLAB3.Models;

namespace KalkulatorWalutLAB3
{
    public partial class MainPage : ContentPage
    {
        List<PozycjaTabA> kursyWalut = new();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Grid_Loaded(object sender, EventArgs e)
        {
            try
            {
                var klient = new HttpClient();
                var dane = await klient.GetStringAsync(new Uri(ApiNBP.daneTabA));

                var tabA = XmlManager.DeserializujXML<TabelaKursow>(dane);
                kursyWalut = tabA.pozycje;

                kursyWalut.Insert(0, new PozycjaTabA() { KodWaluty = "PLN", NazwaWaluty = "Polski Złoty", Przelicznik = "1", KursSredni = "1,0000" });

                CVWalutaWejscie.ItemsSource = kursyWalut;
                CVWalutaWyjscie.ItemsSource = kursyWalut;
            }
            catch
            {

                await Application.Current.MainPage.DisplayAlert("Błąd", "Nie udało się pobrać danych NBP\n\nSpróbuj ponownie później", "OK");
            }
        }


        void Przelicz()
        {
            if (CVWalutaWejscie.SelectedItem == null || CVWalutaWyjscie.SelectedItem == null || EntryKwota.Text == "") return;


            var zWaluty = CVWalutaWejscie.SelectedItem as PozycjaTabA;
            var naWalute = CVWalutaWyjscie.SelectedItem as PozycjaTabA;


            decimal kwota;
            if(decimal.TryParse(EntryKwota.Text, out kwota))
            {
                // tutaj obliczenia
                decimal naPLN = kwota * zWaluty.Kurs;
                decimal wynik = naPLN / naWalute.Kurs;

                LblPrzeliczona.Text = string.Format($"{wynik:f2} {naWalute.KodWaluty}");
            }
            else
            {
                EntryKwota.Text = "";
            }
        }

        private void EntryKwota_TextChanged(object sender, TextChangedEventArgs e)
        {
            Przelicz();
        }

        private void CVWalutaWejscie_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Przelicz();
        }
    }

}
