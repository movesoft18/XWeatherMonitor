using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;
using System.Diagnostics;

namespace XWeatherMonitor1.Services
{
    public class GeolocationService : IGeolocationService
    {
        private CancellationTokenSource? _cancelTokenSource;
        private bool _isListening = false;

        public async Task<Location?> GetCurrentLocationAsync()
        {
            try
            {
                // Проверяем разрешения
                var status = await CheckAndRequestPermissionAsync();
                if (!status)
                {
                    Debug.WriteLine("Нет разрешения на геолокацию");
                    return null;
                }

                var request = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10));

                _cancelTokenSource = new CancellationTokenSource();

                var location = await Geolocation.Default.GetLocationAsync(request, _cancelTokenSource.Token);
                return location;
            }
            catch (PermissionException pex)
            {
                Debug.WriteLine($"Ошибка разрешения: {pex.Message}");
                return null;
            }
            catch (FeatureNotSupportedException fnsEx)
            {
                Debug.WriteLine($"Функция не поддерживается: {fnsEx.Message}");
                return null;
            }
            catch (FeatureNotEnabledException fneEx)
            {
                Debug.WriteLine($"Геолокация отключена: {fneEx.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка получения локации: {ex.Message}");
                return null;
            }
        }

        public async Task<Location?> GetLastKnownLocationAsync()
        {
            try
            {
                var location = await Geolocation.Default.GetLastKnownLocationAsync();
                return location;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка получения последней локации: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> CheckAndRequestPermissionAsync()
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                if (status == PermissionStatus.Granted)
                    return true;

                if (status == PermissionStatus.Denied && DeviceInfo.Platform == DevicePlatform.iOS)
                {
                    // На iOS нельзя запрашивать повторно
                    return false;
                }

                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                return status == PermissionStatus.Granted;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка проверки разрешений: {ex.Message}");
                return false;
            }
        }

        public async Task StartListeningAsync(Action<Location> locationCallback, GeolocationAccuracy accuracy = GeolocationAccuracy.Medium)
        {
            if (_isListening)
                return;

            try
            {
                var status = await CheckAndRequestPermissionAsync();
                if (!status)
                {
                    Debug.WriteLine("Нет разрешения на геолокацию");
                    return;
                }

                var request = new GeolocationListeningRequest(accuracy)
                {
                    // Интервал обновления в миллисекундах
                    MinimumTime = TimeSpan.FromSeconds(5),
                };
                _isListening = true;

                Geolocation.Default.LocationChanged += (sender, e) =>
                {
                    locationCallback?.Invoke(e.Location);
                };

                await Geolocation.Default.StartListeningForegroundAsync(request);
                Debug.WriteLine("Начато прослушивание геолокации");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка начала прослушивания: {ex.Message}");
                _isListening = false;
            }
        }

        public void StopListening()
        {
            if (!_isListening)
                return;

            try
            {
                Geolocation.Default.StopListeningForeground();
                _isListening = false;
                Debug.WriteLine("Остановлено прослушивание геолокации");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка остановки прослушивания: {ex.Message}");
            }
        }
    }
}
