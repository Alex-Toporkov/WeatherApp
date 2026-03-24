using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace WeatherApp.Models
{
    public class WeatherService
    {
        private const string Latitude = "55.7558";
        private const string Longitude = "37.6173";
        private const string ApiKey = "fa8b3df74d4042b9aa7135114252304";

        public async Task<WeatherResponse> GetForecastAsync()
        {
            string url = $"http://api.weatherapi.com/v1/forecast.json?key={ApiKey}&q={Latitude},{Longitude}&days=3";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Timeout = 30000;
            request.UserAgent = "Mozilla/5.0";
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            using (WebResponse response = await request.GetResponseAsync().ConfigureAwait(false))
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream))
            {
                string jsonResponse = await reader.ReadToEndAsync().ConfigureAwait(false);

                // Десериализация в отдельном потоке для избежания deadlock
                return await Task.Run(() => JsonConvert.DeserializeObject<WeatherResponse>(jsonResponse));
            }
        }
    }
}