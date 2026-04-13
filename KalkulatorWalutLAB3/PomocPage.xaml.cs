namespace KalkulatorWalutLAB3
{
    [QueryProperty(nameof(KodWaluty), "kod_waluty")]
    public partial class PomocPage : ContentPage
    {
        private string _kodWaluty = "";

        public string KodWaluty
        {
            get => _kodWaluty;
            set
            {
                _kodWaluty = value;
                LblPowitanie.Text = $"--Hej, {_kodWaluty}";
            }
        }

        public PomocPage()
        {
            InitializeComponent();
        }
    }
}