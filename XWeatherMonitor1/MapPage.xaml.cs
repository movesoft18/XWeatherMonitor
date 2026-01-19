using BruTile.Predefined;
using BruTile.Web;
using Mapsui;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Tiling;
using Mapsui.Tiling.Layers;
using Mapsui.UI.Maui;
using System.Diagnostics;

namespace XWeatherMonitor1
{
    public partial class MapPage : ContentPage
    {
        private double currentLat = 55.7558;
        private double currentLon = 37.6173;
        private int currentZoom = 10;
        MainPage.Position BackupPosition { get; set; }
        private TaskCompletionSource<MainPage.Position> _tcs;

        public Task<MainPage.Position> SelectionTask => _tcs.Task;

        public MapPage(MainPage.Position customPosition)
        {
            try
            {
                InitializeComponent();
                _tcs = new TaskCompletionSource<MainPage.Position>();
                BackupPosition = new MainPage.Position { Latitude = customPosition.Latitude, Longitude = customPosition.Longitude };
                currentLat = customPosition.Latitude;
                currentLon = customPosition.Longitude;
                SetupMap();
                AddInitialPin();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private void SetupMap()
        {
            var map = new Mapsui.Map();
            var osmLayer = CreateOpenStreetMapLayer();
            map.Layers.Add(osmLayer);
            NativeMapControl.Map = map;
            CenterMap(currentLat, currentLon, currentZoom);
            NativeMapControl.MapClicked += OnMapClicked;
            UpdateInfoLabels();
        }

        private ILayer CreateOpenStreetMapLayer()
        {
            var tileSource = new HttpTileSource(
                new GlobalSphericalMercator(),
                "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png",
                new[] { "a", "b", "c" },
                name: "OpenStreetMap"
            );
            return new TileLayer(tileSource);
        }

        private void AddInitialPin()
        {
            // Простой пин для начальной позиции
            var pin = new Pin
            {
                Position = new Position(currentLat, currentLon),
                Label = "Москва",
                Type = PinType.Pin,
                Scale = 0.7f
            };

            NativeMapControl.Pins.Add(pin);
        }

        private void OnMapClicked(object sender, MapClickedEventArgs e)
        {
            try
            {
                currentLon = e.Point.Longitude;
                currentLat = e.Point.Latitude;

                // Обновляем пин
                NativeMapControl.Pins.Clear();
                var newPin = new Pin
                {
                    Position = new Position(currentLat, currentLon),
                    Label = "Выбранная точка",
                    Type = PinType.Pin,
                    Scale = 0.7f
                };
                NativeMapControl.Pins.Add(newPin);

                CenterMap(currentLat, currentLon);
                UpdateInfoLabels();

                Debug.WriteLine($"Клик: {currentLat:F6}, {currentLon:F6}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private void CenterMap(double lat, double lon, int? zoom = null)
        {
            var center = SphericalMercator.FromLonLat(lon, lat);
            if (zoom.HasValue)
                NativeMapControl.Map?.Navigator?.CenterOnAndZoomTo(new MPoint(center.x, center.y), zoom.Value);
            else
                NativeMapControl.Map?.Navigator?.CenterOn(new MPoint(center.x, center.y));
        }

        private void UpdateInfoLabels()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                CoordinatesLabel.Text = $"Координаты: {currentLat:F6}°, {currentLon:F6}°";
            });
        }

        private void OnMoscowClicked(object sender, EventArgs e)
        {
            currentLat = 55.7558;
            currentLon = 37.6173;
            currentZoom = 10;

            NativeMapControl.Pins.Clear();
            AddInitialPin();
            CenterMap(currentLat, currentLon, currentZoom);
            UpdateInfoLabels();
        }

        private void OnSpbClicked(object sender, EventArgs e)
        {
            currentLat = 59.9343;
            currentLon = 30.3351;
            currentZoom = 10;

            NativeMapControl.Pins.Clear();
            var pin = new Pin
            {
                Position = new Position(currentLat, currentLon),
                Label = "Санкт-Петербург",
                Type = PinType.Pin,
                Scale = 0.7f
            };
            NativeMapControl.Pins.Add(pin);

            CenterMap(currentLat, currentLon, currentZoom);
            UpdateInfoLabels();
        }

        private void OnSelectPositionClicked(object sender, EventArgs e)
        {
            _tcs.TrySetResult(new MainPage.Position { Latitude = currentLat, Longitude = currentLon });
            Navigation.PopAsync();
        }

        protected override bool OnBackButtonPressed()
        {
            _tcs.TrySetResult(BackupPosition);
            return base.OnBackButtonPressed();
        }

        private void OnBackButtonClicked(object sender, EventArgs e)
        {
            _tcs.TrySetResult(BackupPosition);
            Navigation.PopAsync();
        }
    }
}