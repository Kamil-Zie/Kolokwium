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
            await WczytajKursy();
        }

        private async Task WczytajKursy(bool wymuszone = false)
        {
            try
            {
                string? xml = null;

                if (!wymuszone && XmlManager.CzyDaneZDzisiaj())
                {
                    xml = XmlManager.OdczytajXmlLokalny();
                }

                if (xml == null)
                {
                    try
                    {
                        var klient = new HttpClient();
                        xml = await klient.GetStringAsync(new Uri(ApiNBP.DaneTabA));
                        XmlManager.ZapiszXmlLokalnie(xml);
                        XmlManager.ZapiszDateAktualizacji(DateTime.Today);
                    }
                    catch
                    {
                        xml = XmlManager.OdczytajXmlLokalny();
                        if (xml == null)
                        {
                            await DisplayAlert("Błąd",
                                "Nie udało się pobrać danych NBP i brak danych lokalnych.",
                                "OK");
                            return;
                        }
                    }
                }

                var tabA = XmlManager.DeserializujXML<TabelaKursow>(xml);
                kursyWalut = tabA.pozycje;
                kursyWalut.Insert(0, new PozycjaTabA
                {
                    KodWaluty = "PLN",
                    NazwaWaluty = "Polski Złoty",
                    Przelicznik = "1",
                    KursSredni = "1,0000"
                });

                CVWalutaWejscie.ItemsSource = kursyWalut;
                CVWalutaWyjscie.ItemsSource = kursyWalut;

                var dataAkt = XmlManager.OdczytajDateAktualizacji();
                LblDataAktualizacji.Text = dataAkt.HasValue
                    ? $"Ostatnia aktualizacja kursów: {dataAkt.Value:dd.MM.yyyy}"
                    : "Brak daty aktualizacji";

                OdtworzWybor();

                if (CVWalutaWejscie.SelectedItem == null)
                    CVWalutaWejscie.SelectedItem = kursyWalut.FirstOrDefault(w => w.KodWaluty == "PLN");
                if (CVWalutaWyjscie.SelectedItem == null)
                    CVWalutaWyjscie.SelectedItem = kursyWalut.FirstOrDefault(w => w.KodWaluty == "PLN");
            }
            catch
            {
                await DisplayAlert("Błąd", "Wystąpił nieoczekiwany błąd.", "OK");
            }
        }

        private void ZapiszWybor()
        {
            if (CVWalutaWejscie.SelectedItem is PozycjaTabA wejscie)
                Preferences.Set("waluta_wejscie", wejscie.KodWaluty);
            if (CVWalutaWyjscie.SelectedItem is PozycjaTabA wyjscie)
                Preferences.Set("waluta_wyjscie", wyjscie.KodWaluty);
        }

        private void OdtworzWybor()
        {
            var kodWejscie = Preferences.Get("waluta_wejscie", "PLN");
            var kodWyjscie = Preferences.Get("waluta_wyjscie", "PLN");

            CVWalutaWejscie.SelectedItem =
                kursyWalut.FirstOrDefault(w => w.KodWaluty == kodWejscie);
            CVWalutaWyjscie.SelectedItem =
                kursyWalut.FirstOrDefault(w => w.KodWaluty == kodWyjscie);
        }

        void Przelicz()
        {
            if (CVWalutaWejscie.SelectedItem == null ||
                CVWalutaWyjscie.SelectedItem == null ||
                string.IsNullOrEmpty(EntryKwota.Text)) return;

            var zWaluty = CVWalutaWejscie.SelectedItem as PozycjaTabA;
            var naWalute = CVWalutaWyjscie.SelectedItem as PozycjaTabA;

            if (decimal.TryParse(EntryKwota.Text, out decimal kwota))
            {
                decimal naPLN = kwota * zWaluty!.Kurs;
                decimal wynik = naPLN / naWalute!.Kurs;
                LblPrzeliczona.Text = $"{wynik:f2} {naWalute.KodWaluty}";
            }
            else
            {
                EntryKwota.Text = "";
            }
        }

        private void EntryKwota_TextChanged(object sender, TextChangedEventArgs e)
            => Przelicz();

        private void CVWaluty_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ZapiszWybor();
            Przelicz();
        }

        private async void btnOProgramie_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("OProgramiePage");
        }

        private async void btnPomoc_Clicked(object sender, EventArgs e)
        {
            var waluta = (CVWalutaWejscie.SelectedItem as PozycjaTabA)?.KodWaluty ?? "PLN";
            await Shell.Current.GoToAsync($"PomocPage?kod_waluty={waluta}");
        }

        private async void MenuAktualizuj_Clicked(object sender, EventArgs e)
        {
            await WczytajKursy(wymuszone: true);
            await DisplayAlert("Aktualizacja", "Kursy zostały zaktualizowane.", "OK");
        }

        private async void MenuAdres_Clicked(object sender, EventArgs e)
        {
            var nowyAdres = await DisplayPromptAsync(
                "Adres źródła danych",
                "Podaj adres URL pliku XML z kursami NBP:",
                initialValue: ApiNBP.DaneTabA,
                maxLength: 300,
                keyboard: Keyboard.Url);

            if (!string.IsNullOrWhiteSpace(nowyAdres))
            {
                ApiNBP.DaneTabA = nowyAdres;
                await DisplayAlert("Zapisano", "Nowy adres źródła został zapisany.", "OK");
            }
        }
    }
}