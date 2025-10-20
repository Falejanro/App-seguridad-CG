using Firebase.Database;
using SeguridadCG.ViewModels;
using SeguridadCG.Views;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SeguridadCG
{
    public partial class App : Application
    {
        // Cliente de Firebase disponible globalmente
        public static FirebaseClient FirebaseClient { get; private set; }

        // Datos del usuario (pueden ser actualizados en el login)
        public static string NombreoAliasctual { get; set; }
        public static string TelefonoActual { get; set; }
        public static string NombreoAliasActual { get; internal set; }
        public static string CorreoActual { get; internal set; }

        public App()
        {
            InitializeComponent();
            UpdateTheme();

            // Inicializa Firebase
            FirebaseClient = new FirebaseClient("https://seguridad-ciudadana-cg-default-rtdb.firebaseio.com/");

            // Maneja cambio de modo (claro / oscuro)
            Application.Current.RequestedThemeChanged += (s, e) => {
                UpdateTheme();
            };

            // Página inicial
            MainPage = new NavigationPage(new Vinicio());
        }

        void UpdateTheme()
        {
            if (Application.Current.RequestedTheme == OSAppTheme.Dark)
            {
                Application.Current.Resources["BackgroundColor"] = Color.Black;
                Application.Current.Resources["TextColor"] = Color.White;
                Application.Current.Resources["ButtonBackgroundColor"] = Color.DarkGreen;
                Application.Current.Resources["CardBackgroundColor"] = Color.FromHex("#1E1E1E");
                Application.Current.Resources["EntryBackgroundColor"] = Color.FromHex("#2C2C2C");
                Application.Current.Resources["PlaceholderColor"] = Color.LightGray;
            }
            else
            {
                Application.Current.Resources["BackgroundColor"] = Color.White;
                Application.Current.Resources["TextColor"] = Color.Black;
                Application.Current.Resources["ButtonBackgroundColor"] = Color.Green;
                Application.Current.Resources["CardBackgroundColor"] = Color.FromHex("#F0F0F0");
                Application.Current.Resources["EntryBackgroundColor"] = Color.White;
                Application.Current.Resources["PlaceholderColor"] = Color.Gray;
            }
        }

        // ✅ Método para iniciar el servicio de ubicación en segundo plano
        public static void IniciarServicioUbicacion()
        {
            Xamarin.Forms.DependencyService.Get<IBackgroundService>()?.Start();
        }
    }
}