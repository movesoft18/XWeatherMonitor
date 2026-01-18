using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Net.Http.Json;
using System.Security.Cryptography;

namespace XWeatherMonitor.Classes
{
    public static class WeatherManager
    {
        public static string apiKey = "df970160e8498542cb823c972d5a8b35";
        public static WeatherItem[] weatherParams = new WeatherItem[]
        {
            new WeatherItem {IconName = "lat.png", ParamName = "Широта:" },
            new WeatherItem {IconName = "lon.png", ParamName = "Долгота:" },
            new WeatherItem {IconName = "wposition.png", ParamName = "Местоположение:" },
            new WeatherItem {IconName = "temperature.png", ParamName = "Температура:" },
            new WeatherItem {IconName = "sens.png", ParamName = "По ощущению:" },
            new WeatherItem {IconName = "humidity.png", ParamName = "Влажнось:" },
            new WeatherItem {IconName = "sky.png", ParamName = "Небо:" },
            new WeatherItem {IconName = "cloudy.png", ParamName = "Облачность:" },
            new WeatherItem {IconName = "pressure.png", ParamName = "Давление:" },
            new WeatherItem {IconName = "visibility.png", ParamName = "Видимость:" },
            new WeatherItem {IconName = "wind.png", ParamName = "Ветер:" },

        };

        public static async Task<OpenWeatherResponse> GetWeather(double lon, double lat)
        {
            using (HttpClient client = new())
            {
                try
                {
                    OpenWeatherResponse weather = await client.GetFromJsonAsync<OpenWeatherResponse>($"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&units=metric&lang=ru&APPID={apiKey}");
                    return weather;
                }
                catch
                {
                    return null;
                }
            }
        }

        public static string WindAngleToDirection(int angle)
        {
            if (angle < 22.5) return "Cев";
            if (angle < 67.5) return "C-В";
            if (angle < 112.5) return "Вост";
            if (angle < 157.5) return "Ю-В";
            if (angle < 202.5) return "Юж";
            if (angle < 247.5) return "Ю-З";
            if (angle < 292.5) return "Зап";
            if (angle < 337.5) return "С-З";
            return "Сев";
        }

        public static (VerticalStackLayout layout, Label[] labels) BuildWeatherParamsList()
        {
            var list = new VerticalStackLayout
            {
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Fill,
            };

            var grid = new Grid
            {
                // HorizontalOptions = LayoutOptions.Fill,
                RowDefinitions =
                {
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star)},
                    new ColumnDefinition{Width = new GridLength(4, GridUnitType.Star)},
                    new ColumnDefinition{Width = new GridLength(4, GridUnitType.Star)}
                }
            };

            var labelsList = new Label[11];

            for (int i = 0; i < weatherParams.Length; i++)
            {
                var image = new Image { Source = ImageSource.FromFile(weatherParams[i].IconName), HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };
                grid.Add(image, 0, i);
                var paramText = new Label { Text = weatherParams[i].ParamName, Padding =  new Thickness(10,0,0,0), TextColor = Colors.DarkGray, HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Center };
                grid.Add(paramText, 1, i);
                labelsList[i] = new Label { Text = weatherParams[i].Value, TextColor = Colors.Black, HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Center };
                grid.Add(labelsList[i], 2, i);

            }
            list.Add(grid);
           
            return (list, labelsList);
        }

        public static void UpdateWeatherListView(ref Label[] labels, OpenWeatherResponse weather)
        {
            /*var scrollView = new ScrollView();
            var list = new VerticalStackLayout
            {
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Fill,
            };
            weatherParams[0].Value = weather.Coord.Lat.ToString();
            weatherParams[1].Value = weather.Coord.Lon.ToString();
            weatherParams[2].Value = weather.Name;
            weatherParams[3].Value = $"{weather.Main.Temp} °C";
            weatherParams[4].Value = $"{weather.Main.Feels_like} °C";
            weatherParams[5].Value = $"{weather.Main.Humidity} %"; ;
            weatherParams[6].Value = weather.Weather[0].Description;
            weatherParams[7].Value = weather.Clouds.All.ToString();
            weatherParams[8].Value = $"{weather.Main.Pressure * 0.75} мм.рт.ст.";
            weatherParams[9].Value = $"{weather.Visibility} м.";
            weatherParams[10].Value = $"{weather.Wind.Speed} м/сек - {WindAngleToDirection(weather.Wind.Deg)}";

            var grid = new Grid
            {
                // HorizontalOptions = LayoutOptions.Fill,
                RowDefinitions =
                {
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                        new RowDefinition{ Height= new GridLength(45, GridUnitType.Absolute) },
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star)},
                    new ColumnDefinition{Width = new GridLength(4, GridUnitType.Star)},
                    new ColumnDefinition{Width = new GridLength(4, GridUnitType.Star)}
                }
            };


            for (int i = 0; i < weatherParams.Length; i++)
            {
                var image = new Image { Source = ImageSource.FromFile(weatherParams[i].IconName), HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };
                grid.Add(image, 0, i);
                var paramText = new Label { Text = weatherParams[i].ParamName, TextColor = Colors.DarkGray, HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Center };
                grid.Add(paramText, 1, i);
                var paramValue = new Label { Text = weatherParams[i].Value, TextColor = Colors.Black, HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Center };
                grid.Add(paramValue, 2, i);

            }
            list.Add(grid);
            list.IsVisible = true;
            scrollView.Content = list;
            return scrollView;*/

            weatherParams[0].Value = weather.Coord.Lat.ToString();
            weatherParams[1].Value = weather.Coord.Lon.ToString();
            weatherParams[2].Value = weather.Name;
            weatherParams[3].Value = $"{weather.Main.Temp} °C";
            weatherParams[4].Value = $"{weather.Main.Feels_like} °C";
            weatherParams[5].Value = $"{weather.Main.Humidity} %"; ;
            weatherParams[6].Value = weather.Weather[0].Description;
            weatherParams[7].Value = weather.Clouds.All.ToString() + "%";
            weatherParams[8].Value = $"{weather.Main.Pressure * 0.75} мм.рт.ст.";
            weatherParams[9].Value = $"{weather.Visibility} м.";
            weatherParams[10].Value = $"{weather.Wind.Speed} м/сек - {WindAngleToDirection(weather.Wind.Deg)}";

            for (int i = 0; i < weatherParams.Length; i++)
            {

                labels[i].Text = weatherParams[i].Value;

            }
        }
    }
}
