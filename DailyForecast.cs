public class DailyForecast
{
    public string Date { get; set; }
    public double High { get; set; }
    public double Low { get; set; }
    public int RainChance { get; set; }
    public double Wind { get; set; }
    public string Result { get; set; }
    public string Reason { get; set; }

    public DailyForecast(string date, double high, double low, int rainChance, double wind)
    {
        Date = date;
        High = high;
        Low = low;
        RainChance = rainChance;
        Wind = wind;
        Result = "";
        Reason = "";
    }

    public void Evaluate(double minTemp, double maxTemp, int maxRain, double maxWind)
    {
        string problems = "";
        if (High < minTemp)       problems += "too cold; ";
        if (High > maxTemp)       problems += "too hot; ";
        if (RainChance > maxRain) problems += "rain chance too high; ";
        if (Wind > maxWind)       problems += "too windy; ";

        // Uses || : any condition WAY off -> Not Recommended
        if (RainChance > maxRain + 20 || Wind > maxWind + 10 ||
            High < minTemp - 10 || High > maxTemp + 10)
        {
            Result = "Not Recommended";
            Reason = "Way outside your limits: " + problems;
        }
        // Uses && : everything within limits -> Recommended
        else if (High >= minTemp && High <= maxTemp &&
                 RainChance <= maxRain && Wind <= maxWind)
        {
            Result = "Recommended";
            Reason = "All conditions match your preferences.";
        }
        else
        {
            Result = "Acceptable";
            Reason = "Slightly outside your limits: " + problems;
        }
    }
}