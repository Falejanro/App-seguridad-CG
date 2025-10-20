using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.OS;
using Acr.UserDialogs;
using Plugin.Fingerprint;
using Xamarin.Forms.Maps;
using Xamarin.Essentials;
using Android;
using Android.Content;
using Plugin.FirebasePushNotification;
using Firebase;
using System.Collections.Generic;
using System.Linq;

namespace SeguridadCG.Droid
{
    [Activity(Label = "SeguridadCG", Icon = "@mipmap/ic_launcher", Theme = "@style/MainTheme", MainLauncher = true,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation)]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        const int RequestPermissionsId = 1001;

        readonly string[] RequiredPermissions =
        {
            Manifest.Permission.Camera,
            Manifest.Permission.RecordAudio,
            Manifest.Permission.AccessFineLocation,
            Manifest.Permission.AccessCoarseLocation
        };

        protected override void OnCreate(Bundle savedInstanceState)
        {
            TabLayoutResource = Resource.Layout.Tabbar;
            ToolbarResource = Resource.Layout.Toolbar;

            base.OnCreate(savedInstanceState);

            // Fondo transparente para la status bar
            Window.AddFlags(Android.Views.WindowManagerFlags.LayoutNoLimits);
            Window.ClearFlags(Android.Views.WindowManagerFlags.TranslucentStatus);
            Window.SetStatusBarColor(Android.Graphics.Color.Transparent);

            // Inicialización de librerías esenciales
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            Xamarin.Forms.Forms.Init(this, savedInstanceState);
            Xamarin.FormsMaps.Init(this, savedInstanceState);
            UserDialogs.Init(this);
            CrossFingerprint.SetCurrentActivityResolver(() => this);

            // Firebase manual
            var options = new FirebaseOptions.Builder()
                .SetApplicationId("1:1064543544376:android:42ed8e6c9aa0cd549d72cd")
                .SetApiKey("AIzaSyCRzjF-ySt8AqjiS6vy1h_M2v8ioXnlztc")
                .SetDatabaseUrl("https://seguridad-ciudadana-cg-default-rtdb.firebaseio.com")
                .SetStorageBucket("seguridad-ciudadana-cg.appspot.com")
                .Build();

            try
            {
                var app = FirebaseApp.InitializeApp(this, options);
                if (app == null)
                    app = FirebaseApp.Instance;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ Firebase Init Error: " + ex.Message);
            }

            FirebasePushNotificationManager.ProcessIntent(this, Intent);
            FirebasePushNotificationManager.Initialize(this, true);

            CrossFirebasePushNotification.Current.OnNotificationReceived += (s, p) =>
            {
                System.Diagnostics.Debug.WriteLine("🔔 Notificación recibida");
            };

            CrossFirebasePushNotification.Current.OnNotificationOpened += (s, p) =>
            {
                System.Diagnostics.Debug.WriteLine("📬 Notificación abierta");
            };

            SolicitarPermisos();

            LoadApplication(new App());
        }

        protected override void OnNewIntent(Intent intent)
        {
            base.OnNewIntent(intent);
            FirebasePushNotificationManager.ProcessIntent(this, intent);
        }

        private void SolicitarPermisos()
        {
            if ((int)Build.VERSION.SdkInt < 23)
                return;

            var permisosNoOtorgados = new List<string>();
            foreach (var permiso in RequiredPermissions)
            {
                if (CheckSelfPermission(permiso) != Permission.Granted)
                    permisosNoOtorgados.Add(permiso);
            }

            if (permisosNoOtorgados.Any())
            {
                RequestPermissions(permisosNoOtorgados.ToArray(), RequestPermissionsId);
            }
            else
            {
                VerificarYSolicitarGPS();
            }
        }

        private void VerificarYSolicitarGPS()
        {
            var locationManager = (Android.Locations.LocationManager)GetSystemService(LocationService);
            bool isGpsEnabled = locationManager.IsProviderEnabled(Android.Locations.LocationManager.GpsProvider);

            if (!isGpsEnabled)
            {
                Intent intent = new Intent(Android.Provider.Settings.ActionLocationSourceSettings);
                intent.AddFlags(ActivityFlags.NewTask);
                StartActivity(intent);
            }
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == RequestPermissionsId)
            {
                bool allGranted = grantResults.All(result => result == Permission.Granted);

                if (allGranted)
                {
                    UserDialogs.Instance.Toast("Permisos concedidos correctamente");
                    VerificarYSolicitarGPS();
                }
                else
                {
                    UserDialogs.Instance.Alert("Permisos limitados.\nAlgunos permisos no fueron concedidos. Puedes activarlos manualmente si lo deseas.", "Permisos limitados", "OK");
                }
            }

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}
