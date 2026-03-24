using System;
using System.Collections.Generic;

namespace WeatherApp.Models
{
    // Корневой объект ответа
    public class WeatherResponse
    {
        public Location location { get; set; }
        public Current current { get; set; }
        public Forecast forecast { get; set; }
    }

    // Информация о местоположении
    public class Location
    {
        public string name { get; set; }
        public string region { get; set; }
        public string country { get; set; }
        public double lat { get; set; }
        public double lon { get; set; }
        public string localtime { get; set; }
    }

    // Текущая погода
    public class Current
    {
        public double temp_c { get; set; }
        public double temp_f { get; set; }
        public Condition condition { get; set; }
        public double wind_kph { get; set; }
        public double humidity { get; set; }
        public double feelslike_c { get; set; }
        public double uv { get; set; }
    }

    // Описание погодного состояния
    public class Condition
    {
        public string text { get; set; }
        public string icon { get; set; }
        public int code { get; set; }
    }

    // Прогноз
    public class Forecast
    {
        public List<ForecastDay> forecastday { get; set; }
    }

    // Прогноз на день
    public class ForecastDay
    {
        public string date { get; set; }
        public Day day { get; set; }
        public List<Hour> hour { get; set; }
    }

    // Данные за день
    public class Day
    {
        public double avgtemp_c { get; set; }
        public double maxtemp_c { get; set; }
        public double mintemp_c { get; set; }
        public Condition condition { get; set; }
        public double daily_chance_of_rain { get; set; }
    }

    // Почасовая погода
    public class Hour
    {
        public string time { get; set; }
        public double temp_c { get; set; }
        public Condition condition { get; set; }
        public double chance_of_rain { get; set; }
    }
}