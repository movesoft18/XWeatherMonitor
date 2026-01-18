using XWeatherMonitor.Classes;
using XWeatherMonitor1;
using XWeatherMonitor1.Services;
using System.Threading.Tasks;
using System.Diagnostics;
using XWeatherMonitor1.Classes;
namespace XWeatherMonitor1;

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
        InitializeComponent();
        CustomPosition = new Position();
        MyPosition = new Position();

        Title = "Монитор погоды";
        (var layout, weatherValues) = WeatherManager.BuildWeatherParamsList();
        weatherListView.Content = layout;
        UpdateWeather(WeatherPosition);
    }

    private void MyPositionButtonClick(object sender, EventArgs e)
    {
        useMyPosition = true;
        MyPositionButton.BackgroundColor = Colors.LightBlue;
        MapPositionButton.BackgroundColor = Colors.White;
        UpdateWeather(WeatherPosition);
    }
    private async void MapPositionButtonClick(object sender, EventArgs e)
    {
        useMyPosition = false;
        MyPositionButton.BackgroundColor = Colors.White;
        MapPositionButton.BackgroundColor = Colors.LightBlue;
        var mapPage = new MapPage(CustomPosition);
        await Navigation.PushAsync(mapPage);
        var result = await mapPage.SelectionTask;
        if (result != null)
            CustomPosition = result;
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
            }
            else if (MyLocation.status == PermissionStatus.Denied)
            {
                await DisplayAlert(
                    "Требуется разрешение",
                    "Для определения местоположения необходимо разрешение на геолокацию",
                    "OK"
                );
            }
            else if (location == null)
            {
                await DisplayAlert(
                    "Ошибка",
                    "Не удалось определить местоположение. Используется местоположение по умолчанию",
                    "OK"
                );
            }
            else
            {
                position.Latitude = location.Latitude;
                position.Longitude = location.Longitude;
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

