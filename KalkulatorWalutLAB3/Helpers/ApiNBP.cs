namespace KalkulatorWalutLAB3.Helpers
{
    public class ApiNBP
    {
        private const string PrefKeyUrl = "nbp_url";
        private const string DefaultUrl = "https://static.nbp.pl/dane/kursy/xml/LastA.xml";

        public static string DaneTabA
        {
            get => Preferences.Get(PrefKeyUrl, DefaultUrl);
            set => Preferences.Set(PrefKeyUrl, value);
        }
    }
}