using System;
using Microsoft.Maui.Devices.Sensors;


namespace XWeatherMonitor1.Services
{
    public interface IGeolocationService
    {
        Task<Location?> GetCurrentLocationAsync();
        Task<Location?> GetLastKnownLocationAsync();
        Task<bool> CheckAndRequestPermissionAsync();
        Task StartListeningAsync(Action<Location> locationCallback, GeolocationAccuracy accuracy = GeolocationAccuracy.Medium);
        void StopListening();
    }
}
