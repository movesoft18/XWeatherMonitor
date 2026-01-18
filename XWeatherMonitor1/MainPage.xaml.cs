using XWeatherMonitor.Classes;
using XWeatherMonitor1;
using XWeatherMonitor1.Services;
using System.Threading.Tasks;
using System.Diagnostics;
using XWeatherMonitor1.Classes;
using Microsoft.Maui.Storage;

namespace XWeatherMonitor1
{

    public partial class MainPage : ContentPage
    {
        public class Position
        {
            public double Longitude { get; set; } = 37.620393;
            public double Latitude { get; set; } = 55.753960;
        }
        private Position CustomPosition { get; set; }
        private Position MyPosition { get; set; }
        public Position WeatherPosition => useMyPosition ? MyPosition : CustomPosition;
        bool useMyPosition = true;
        Label[] weatherValues;

        public MainPage()
        {
            async void LoadedHandler(object? sender, EventArgs e)
            {
                // Сразу отписываемся
                this.Loaded -= LoadedHandler;

                await Task.Delay(100);
                UpdateWeather(WeatherPosition);
            }
            InitializeComponent();
            CustomPosition = new Position();
            MyPosition = new Position();
            LoadSettings();
            Title = "Монитор погоды";
            (var layout, weatherValues) = WeatherManager.BuildWeatherParamsList();
            weatherListView.Content = layout;

            this.Loaded += LoadedHandler;
        }

        void LoadSettings()
        {
            MyPosition.Longitude = Preferences.Get("last_longitude", MyPosition.Longitude);
            MyPosition.Latitude = Preferences.Get("last_latitude", MyPosition.Latitude);
            CustomPosition.Longitude = Preferences.Get("map_longitude", CustomPosition.Longitude);
            CustomPosition.Latitude = Preferences.Get("map_latitude", CustomPosition.Latitude);
            useMyPosition = Preferences.Get("use_my_position", useMyPosition);
            MyPositionButton.BackgroundColor = useMyPosition ? Colors.LightBlue : Colors.White;
            MapPositionButton.BackgroundColor = !useMyPosition ? Colors.LightBlue : Colors.White;
        }

        private void MyPositionButtonClick(object sender, EventArgs e)
        {
            useMyPosition = true;
            Preferences.Set("use_my_position", useMyPosition);
            MyPositionButton.BackgroundColor = Colors.LightBlue;
            MapPositionButton.BackgroundColor = Colors.White;
            UpdateWeather(WeatherPosition);
        }
        private async void MapPositionButtonClick(object sender, EventArgs e)
        {
            useMyPosition = false;
            Preferences.Set("use_my_position", useMyPosition);
            MyPositionButton.BackgroundColor = Colors.White;
            MapPositionButton.BackgroundColor = Colors.LightBlue;
            var mapPage = new MapPage(CustomPosition);
            await Navigation.PushAsync(mapPage);
            var result = await mapPage.SelectionTask;
            if (result != null)
            {
                CustomPosition = result;
                Preferences.Set("map_longitude", result.Longitude);
                Preferences.Set("map_latitude", result.Latitude);
            }
            UpdateWeather(WeatherPosition);
        }

        async void UpdateWeather(Position position)
        {
            ActivityIndicator activityIndicator = new()
            {
                IsRunning = false,
                Color = Colors.Blue,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
            };
            Label loadingText = new Label
            {
                Text = "Загрузка данных...",
                FontSize = 12,
                TextColor = Colors.Black,
                HorizontalOptions = LayoutOptions.Center,
            };
            VerticalStackLayout loadingView = new VerticalStackLayout()
            {
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
            };

            MyPositionButton.IsVisible = false;
            MapPositionButton.IsVisible = false;
            UpdateButton.IsVisible = false;
            layoutGrid.Remove(weatherListView);
            activityIndicator.IsRunning = true;
            loadingView.Add(activityIndicator);
            loadingView.Add(loadingText);
            layoutGrid.Add(loadingView, 0, 1);
            layoutGrid.SetColumnSpan(loadingView, 2);

            if (useMyPosition)
            {
                var location = await MyLocation.GetLocationAsync();
                if (location != null)
                {
                    position.Latitude = location.Latitude;
                    position.Longitude = location.Longitude;
                    Preferences.Set("last_longitude", position.Longitude);
                    Preferences.Set("last_latitude", position.Latitude);
                }
                if (MyLocation.status == PermissionStatus.Denied)
                {
                    Debug.WriteLine("before alert");
                    await DisplayAlert(
                    "Требуется разрешение",
                    "Для определения местоположения необходимо разрешение на геолокацию",
                    "OK"
                    );
                    Debug.WriteLine("after alert");
                }
                if (location == null)
                {
                    await DisplayAlert(
                        "Ошибка",
                        "Не удалось определить местоположение. Используется местоположение по умолчанию",
                        "OK"
                    );
                }
            }

            var weather = await WeatherManager.GetWeather(position.Longitude, position.Latitude);
            if (weather != null)
            {
                WeatherManager.UpdateWeatherListView(ref weatherValues, weather);
            }
            else
            {
                await DisplayAlert(
                    "Ошибка",
                    "Не удалось получить данные о погоде. Проверьте сетевое соединение",
                    "OK"
                );
            }
            layoutGrid.Remove(loadingView);
            layoutGrid.Add(weatherListView, 0, 1);
            layoutGrid.SetColumnSpan(weatherListView, 2);
            MyPositionButton.IsVisible = true;
            MapPositionButton.IsVisible = true;
            UpdateButton.IsVisible = true;
        }

        private void OnUpdateClicked(object sender, EventArgs e)
        {
            UpdateWeather(WeatherPosition);
        }
    }

}