namespace KalkulatorWalutLAB3
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("OProgramiePage", typeof(OProgramiePage));
            Routing.RegisterRoute("PomocPage", typeof(PomocPage));
        }
    }
}