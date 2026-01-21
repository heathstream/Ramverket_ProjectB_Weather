using MauiProjectBWeather.Models;
using MauiProjectBWeather.Views;

namespace MauiProjectBWeather
{
    public partial class AppShell : Shell
    {
        static int NO_OF_CITIES = 10;
        public AppShell()
        {
            InitializeComponent();

            var cities = CityPicture.List.ToList();
            for (int i = 0; i < NO_OF_CITIES; i++)
            {
                if (cities[i] == null) break;
                var city = cities[i];
                Items.Add(new ShellContent()
                {
                    Title = $"{city.Name}",
                    Route = city.ImageSrc.ToLower().Replace(".jpg", null),
                    ContentTemplate = new DataTemplate(() => new ForecastPage(city))
                });
            }
        }
    }
}
