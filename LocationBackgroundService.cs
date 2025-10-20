using Android.App;
using Android.Content;
using Android.OS;
using Android.Util;
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Threading;
using Xamarin.Essentials;
using Plugin.Geolocator;
using Plugin.Geolocator.Abstractions;
using System.Threading.Tasks;

namespace SeguridadCG.Droid
{
    [Service(Enabled = true, Exported = false)]
    public class LocationBackgroundService : Service
    {
        CancellationTokenSource _cts;
        const int NotificationId = 1001;
        const string ChannelId = "ubicacion_channel";
        private IGeolocator _locator;

        public override IBinder OnBind(Intent intent) => null;

        public override void OnCreate()
        {
            base.OnCreate();
            CrearCanalNotificacion();
        }

        public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
        {
            _cts = new CancellationTokenSource();

            var notification = new Notification.Builder(this, ChannelId)
                .SetContentTitle("Ubicación activa")
                .SetContentText("Tu ubicación se está enviando en tiempo real.")
                .SetSmallIcon(Resource.Mipmap.icon)
                .SetOngoing(true)
                .Build();

            StartForeground(NotificationId, notification);

            // Iniciar el seguimiento continuo de ubicación
            IniciarSeguimientoUbicacion();

            return StartCommandResult.Sticky;
        }

        public override void OnDestroy()
        {
            _cts?.Cancel();
            if (_locator != null && _locator.IsListening)
                _locator.StopListeningAsync();
            base.OnDestroy();
        }

        private void CrearCanalNotificacion()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var channel = new NotificationChannel(ChannelId, "Ubicación en segundo plano", NotificationImportance.Default)
                {
                    Description = "Envío de ubicación en segundo plano"
                };

                var notificationManager = (NotificationManager)GetSystemService(NotificationService);
                notificationManager.CreateNotificationChannel(channel);
            }
        }

        private void IniciarSeguimientoUbicacion()
        {
            _locator = CrossGeolocator.Current;
            _locator.DesiredAccuracy = 3; // máxima precisión posible

            var settings = new ListenerSettings
            {
                ActivityType = ActivityType.Other,
                AllowBackgroundUpdates = true,
                ListenForSignificantChanges = false,
                PauseLocationUpdatesAutomatically = false,
                DeferLocationUpdates = false
            };

            _locator.PositionChanged += async (s, e) =>
            {
                var pos = e.Position;
                // Envía cada nueva posición si la precisión es buena (≤ 10 metros)
                if (pos.Accuracy <= 10)
                {
                    await GuardarUbicacionEnFirebase(pos.Latitude, pos.Longitude);
                }
            };

            // Actualiza cada segundo, sin distancia mínima
            _locator.StartListeningAsync(TimeSpan.FromSeconds(1), 0, true, settings);
        }

        private async Task GuardarUbicacionEnFirebase(double latitud, double longitud)
        {
            try
            {
                var firebase = App.FirebaseClient;
                if (firebase != null)
                {
                    string userId = Preferences.Get("AliasPersistente", "Anonimo").Trim();
                    string correo = Preferences.Get("CorreoGuardado", "desconocido@correo.com");

                    await firebase
                        .Child("UbicacionesTiempoReal")
                        .Child(userId)
                        .PutAsync(new
                        {
                            latitud = latitud,
                            longitud = longitud,
                            hora = DateTime.Now.ToString("HH:mm:ss"),
                            fecha = DateTime.Now.ToString("dd/MM/yyyy"),
                            nombreAlias = userId,
                            correo = correo,
                            habilitado = true
                        });

                    Log.Info("LocationService", $"Ubicación enviada: {latitud}, {longitud}");
                }
            }
            catch (Exception ex)
            {
                Log.Error("LocationService", $"Error al enviar ubicación: {ex.Message}");
            }
        }
    }
}