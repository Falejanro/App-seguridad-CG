using Android.Content;
using SeguridadCG.Droid;
using SeguridadCG.ViewModels;
using Xamarin.Forms;

[assembly: Dependency(typeof(BackgroundServiceImplementation))]
namespace SeguridadCG.Droid
{
    public class BackgroundServiceImplementation : IBackgroundService
    {
        public void Start()
        {
            var intent = new Intent(Android.App.Application.Context, typeof(LocationBackgroundService));
            Android.App.Application.Context.StartService(intent);
        }

        public void Stop()
        {
            var intent = new Intent(Android.App.Application.Context, typeof(LocationBackgroundService));
            Android.App.Application.Context.StopService(intent);
        }
    }
}
