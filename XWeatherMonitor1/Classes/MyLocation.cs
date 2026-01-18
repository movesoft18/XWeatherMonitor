using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XWeatherMonitor1.Classes
{
    public static class MyLocation
    {
        public static PermissionStatus status = PermissionStatus.Unknown;

        public static async Task<PermissionStatus> CheckAndRequestLocationPermission()
        {
            // Проверяем текущий статус
            status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

            // Если уже разрешено - возвращаем
            if (status == PermissionStatus.Granted)
                return status;

            // Если на iOS отказано - нельзя запрашивать повторно
            if (status == PermissionStatus.Denied && DeviceInfo.Platform == DevicePlatform.iOS)
                return status;

            // Запрашиваем разрешение
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            return status;
        }

        public static async Task<Location?> GetLocationAsync()
        {
            try
            {
                // 1. Проверяем и запрашиваем разрешение
                var status = await CheckAndRequestLocationPermission();
                if (status != PermissionStatus.Granted)
                {
                    return null;
                }

                // 2. Получаем текущее местоположение
                var request = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10));

                var location = await Geolocation.Default.GetLocationAsync(request);

                if (location == null)
                {
                    return null;
                }
                else
                {
                    return location;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка геолокации: {ex.Message}");
            }
            return null;
        }
    }
}
