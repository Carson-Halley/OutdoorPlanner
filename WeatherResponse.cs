public class WeatherResponse
{
    public DailyData daily { get; set; }
}

public class DailyData
{
    public string[] time { get; set; }
    public double[] temperature_2m_max { get; set; }
    public double[] temperature_2m_min { get; set; }
    public int[] precipitation_probability_max { get; set; }
    public double[] wind_speed_10m_max { get; set; }
}