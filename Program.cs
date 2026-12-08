using System.Text.Json;

string[] cityNames  = { "Norman, Oklahoma", "Dallas, Texas", "Denver, Colorado" };
double[] latitudes  = { 35.22, 32.78, 39.74 };
double[] longitudes = { -97.44, -96.80, -104.99 };

HttpClient client = new HttpClient();
string again = "Y";

Console.WriteLine("SMART OUTDOOR ACTIVITY PLANNER");

while (again == "Y")
{
    Console.WriteLine("\nSelect a location:");
    for (int i = 0; i < cityNames.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {cityNames[i]}");
    }
    Console.Write("Enter your choice: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    // PREVENTION #1: menu choice must be in range
    while (choice < 1 || choice > cityNames.Length)
    {
        Console.Write($"Invalid choice. Enter a number from 1 to {cityNames.Length}: ");
        choice = Convert.ToInt32(Console.ReadLine());
    }
    int index = choice - 1;

    Console.Write("\nEnter your outdoor activity: ");
    string activity = Console.ReadLine();

    Console.Write("Preferred minimum temperature (F): ");
    double minTemp = Convert.ToDouble(Console.ReadLine());
    Console.Write("Preferred maximum temperature (F): ");
    double maxTemp = Convert.ToDouble(Console.ReadLine());

    // PREVENTION #2: minimum must be lower than maximum
    while (minTemp >= maxTemp)
    {
        Console.WriteLine("Minimum must be LOWER than maximum. Please try again.");
        Console.Write("Preferred minimum temperature (F): ");
        minTemp = Convert.ToDouble(Console.ReadLine());
        Console.Write("Preferred maximum temperature (F): ");
        maxTemp = Convert.ToDouble(Console.ReadLine());
    }

    Console.Write("Maximum precipitation probability (%): ");
    int maxRain = Convert.ToInt32(Console.ReadLine());
    while (maxRain < 0 || maxRain > 100)
    {
        Console.Write("Must be between 0 and 100. Try again: ");
        maxRain = Convert.ToInt32(Console.ReadLine());
    }

    Console.Write("Maximum wind speed (mph): ");
    double maxWind = Convert.ToDouble(Console.ReadLine());
    while (maxWind < 0)
    {
        Console.Write("Wind speed can't be negative. Try again: ");
        maxWind = Convert.ToDouble(Console.ReadLine());
    }

    Console.WriteLine("\nRetrieving weather forecast...");
    string url = $"https://api.open-meteo.com/v1/forecast?latitude={latitudes[index]}&longitude={longitudes[index]}"
               + "&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max"
               + "&temperature_unit=fahrenheit&wind_speed_unit=mph"
               + "&timezone=America%2FChicago&forecast_days=7";

    string json = await client.GetStringAsync(url);
    WeatherResponse weather = JsonSerializer.Deserialize<WeatherResponse>(json);

    string[] dates      = weather.daily.time;
    double[] highs      = weather.daily.temperature_2m_max;
    double[] lows       = weather.daily.temperature_2m_min;
    int[]    rainChance = weather.daily.precipitation_probability_max;
    double[] winds      = weather.daily.wind_speed_10m_max;

    DailyForecast[] days = new DailyForecast[dates.Length];
    for (int i = 0; i < dates.Length; i++)
    {
        days[i] = new DailyForecast(dates[i], highs[i], lows[i], rainChance[i], winds[i]);
    }

    Console.WriteLine("Evaluating your preferences...\n");

    int recommendedCount = 0;
    int acceptableCount = 0;
    int notRecommendedCount = 0;

    string reportText = "";
    reportText += "SMART OUTDOOR ACTIVITY PLANNER - RECOMMENDATION REPORT\n";
    reportText += $"Location: {cityNames[index]}\n";
    reportText += $"Activity: {activity}\n";
    reportText += $"Preferences: {minTemp}-{maxTemp} F, rain <= {maxRain}%, wind <= {maxWind} mph\n\n";
    reportText += $"{"Date",-12}{"High/Low (F)",-14}{"Rain (%)",-10}{"Wind (mph)",-12}{"Result",-17}Reason\n";
    reportText += new string('-', 110) + "\n";

    foreach (DailyForecast day in days)
    {
        day.Evaluate(minTemp, maxTemp, maxRain, maxWind);

        if (day.Result == "Recommended")
            recommendedCount++;
        else if (day.Result == "Acceptable")
            acceptableCount++;
        else
            notRecommendedCount++;

        string temps = $"{day.High:F0} / {day.Low:F0}";
        reportText += $"{day.Date,-12}{temps,-14}{day.RainChance,-10}{day.Wind,-12:F1}{day.Result,-17}{day.Reason}\n";
    }

    reportText += "\nRecommendation Summary\n";
    reportText += $"Recommended: {recommendedCount} days\n";
    reportText += $"Acceptable: {acceptableCount} days\n";
    reportText += $"Not Recommended: {notRecommendedCount} days\n\n";
    reportText += "Weather data provided by Open-Meteo (https://open-meteo.com)\n";

    Console.WriteLine(reportText);

    Console.Write("Would you like to save this report? (Y/N): ");
    string save = Console.ReadLine().ToUpper();
    if (save == "Y")
    {
        File.WriteAllText("WeatherReport.txt", reportText);
        Console.WriteLine($"Report saved to {Path.GetFullPath("WeatherReport.txt")}");
    }

    Console.Write("\nWould you like to evaluate another activity? (Y/N): ");
    again = Console.ReadLine().ToUpper();
}

Console.WriteLine("\nThank you for using the Outdoor Activity Planner.");
Console.WriteLine("Weather data provider: Open-Meteo");