namespace AssistantLogic.Tests;
using AssistantDatabase.Model;
using AssistantLogic.Model;
using AssistantLogic.Triggers.Weather;

[TestClass]
public class TriggerWeatherTest
{
    [DataTestMethod]
    [DataRow(-5, false, DisplayName = "temperatura ujemna")]
    [DataRow(9, false, DisplayName = "tuż pod dolną granicą")]
    [DataRow(10, true, DisplayName = "dolna granica (włącznie) ")]
    [DataRow(15, true, DisplayName = "środek")]
    [DataRow(20, true, DisplayName = "górna granica (włącznie) ")]
    [DataRow(21, false, DisplayName = "tuż nad górną granicą")]
    public void IsRun_ShouldMatchTemperatureRange(int temperature, bool expected)
     {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(WeatherType.Default, "10;20;0;12");
        PlanDayParameters planDay = CreateParameters(temperature, ScaleWind.Calm);
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(-6, false, DisplayName = "temperatura ujemna poza zakresem")]
    [DataRow(-5, true, DisplayName = "dolna granica (włącznie) ")]
    [DataRow(0, true, DisplayName = "środek")]
    [DataRow(5, true, DisplayName = "górna granica (włącznie) ")]
    [DataRow(6, false, DisplayName = "temperatura dodatnia poza zakresem")]
    public void IsRun_ShouldMatchTemperatureRangeWithNegativeNumber(int temperature, bool expected)
    {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(WeatherType.Default, "-5;5;0;12");
        PlanDayParameters planDay = CreateParameters(temperature, ScaleWind.Calm);
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(-40, ";;0;12", true, DisplayName = "bez limitów dla -40 stopni")]
    [DataRow(0, ";;0;12", true, DisplayName = "bez limitów dla 0 stopni")]
    [DataRow(45, ";;0;12", true, DisplayName = "bez limitów dla 45 stopni")]
    [DataRow(-40, ";20;0;12", true, DisplayName = "tylko górny limit -40 stopni")]
    [DataRow(20, ";20;0;12", true, DisplayName = "tylko górny limit 20 stopni")]
    [DataRow(21, ";20;0;12", false, DisplayName = "tylko górny limit 21 stopni")]
    [DataRow(9, "10;;0;12", false, DisplayName = "tylko dolny limit 9 stopni")]
    [DataRow(10, "10;;0;12", true, DisplayName = "tylko dolny limit 10 stopni")]
    [DataRow(60, "10;;0;12", true, DisplayName = "tylko dolny limit 60 stopni")]
    public void IsRun_ShouldMatchValidTemperatureRange(int temperature, string data, bool expected)
    {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(WeatherType.Default, data);
        PlanDayParameters planDay = CreateParameters(temperature, ScaleWind.Calm);
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(ScaleWind.LightAir, false, DisplayName = "Powiew")]
    [DataRow(ScaleWind.LightBreeze, true, DisplayName = "Słaby wiatr")]
    [DataRow(ScaleWind.ModerateBreeze, true, DisplayName = "Umiarkowany wiatr")]
    [DataRow(ScaleWind.FreshBreeze, true, DisplayName = "Dość silny wiatr")]
    [DataRow(ScaleWind.StrongBreeze, false, DisplayName = "Silny wiatr")]
    public void IsRun_ShouldMatchWindRange(ScaleWind scaleWind, bool expected)
    {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(WeatherType.Default, $"-50;60;{(int)ScaleWind.LightBreeze};{(int)ScaleWind.FreshBreeze}");
        PlanDayParameters planDay = CreateParameters(10, scaleWind);
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(RainLevel.NoneRain, false, DisplayName = "None rain")]
    [DataRow(RainLevel.LightRain, true, DisplayName = "Light rain")]
    [DataRow(RainLevel.ModerateRain, true, DisplayName = "Moderate rain")]
    [DataRow(RainLevel.HeavyIntensityRain, true, DisplayName = "Heavy intensity rain (górna granica)")]
    [DataRow(RainLevel.VeryHeavyRain, false, DisplayName = "Very heavy rain")]
    public void IsRun_ShouldMatchRainRange(RainLevel rain, bool expected)
    {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(WeatherType.Rain, $"-50;60;{(int)RainLevel.LightRain};{(int)RainLevel.HeavyIntensityRain};{(int)ScaleWind.Calm};{(int)ScaleWind.Hurricane}");
        PlanDayParameters planDay = CreateParameters(10, ScaleWind.Calm, WeatherType.Rain, rain);
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(RainLevel.NoneRain, false, DisplayName = "None rain")]
    [DataRow(RainLevel.LightRain, true, DisplayName = "Light rain")]
    [DataRow(RainLevel.ModerateRain, false, DisplayName = "Moderate rain")]
    public void IsRun_ShouldMatchTheSameRainRange(RainLevel rain, bool expected)
    {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(WeatherType.Rain, $"-50;60;{(int)RainLevel.LightRain};{(int)RainLevel.LightRain};{(int)ScaleWind.Calm};{(int)ScaleWind.Hurricane}");
        PlanDayParameters planDay = CreateParameters(10, ScaleWind.Calm, WeatherType.Rain, rain);
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(RainLevel.ModerateRain, ScaleWind.ModerateBreeze, -70, false, DisplayName = "Moderate Rain, ModerateBreeze and -70 degrees")]
    [DataRow(RainLevel.ModerateRain, ScaleWind.Hurricane, 30, false, DisplayName = "Moderate Rain, Hurricane and 30 degrees")]
    [DataRow(RainLevel.ModerateRain, ScaleWind.ModerateBreeze, 10, true, DisplayName = "wszystkie kryteria spełnione")]
    public void IsRun_ShouldMatchRainRangeTemperatureAndScaleWind(RainLevel rain, ScaleWind wind, int temperature, bool expected)
    {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(WeatherType.Rain, $"-50;60;{(int)RainLevel.LightRain};{(int)RainLevel.HeavyIntensityRain};{(int)ScaleWind.LightBreeze};{(int)ScaleWind.HighWind}");
        PlanDayParameters planDay = CreateParameters(temperature, wind, WeatherType.Rain, rain);
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(SnowLevel.NoneSnow, false, DisplayName = "None snow")]
    [DataRow(SnowLevel.LightSnow, true, DisplayName = "Light snow")]
    [DataRow(SnowLevel.Snow, true, DisplayName = "Snow")]
    [DataRow(SnowLevel.HeavySnow, true, DisplayName = "Heavy snow")]
    [DataRow(SnowLevel.Sleet, false, DisplayName = "Sleet")]
    public void IsRun_ShouldMatchSnowRange(SnowLevel snow, bool expected)
    {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(WeatherType.Snow, $"-50;60;{(int)SnowLevel.LightSnow};{(int)SnowLevel.HeavySnow};{(int)ScaleWind.Calm};{(int)ScaleWind.Hurricane}");
        PlanDayParameters planDay = CreateParameters(1, ScaleWind.Calm, WeatherType.Snow, RainLevel.NoneRain, snow);
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(WeatherType.Thunderstorm, WeatherType.Drizzle, false, DisplayName = "Thunderstorm = Drizzle")]
    [DataRow(WeatherType.Drizzle, WeatherType.Drizzle, true, DisplayName = "Drizzle = Drizzle")]
    [DataRow(WeatherType.Clouds, WeatherType.Clouds, true, DisplayName = "Clouds = Clouds")]
    [DataRow(WeatherType.Ash, WeatherType.Sand, false, DisplayName = "Ash = Sand")]
    [DataRow(WeatherType.Thunderstorm, WeatherType.Tornado, false, DisplayName = "Thunderstorm = Tornado")]
    public void IsRun_ShouldMatchAnotherWeatherType(WeatherType weatherType, WeatherType declaredWeatherType, bool expected)
    {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(weatherType, $"-50;60;{(int)ScaleWind.Calm};{(int)ScaleWind.Hurricane}");
        PlanDayParameters planDay = CreateParameters(10, ScaleWind.Calm, declaredWeatherType);
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(false, DisplayName = "Brak pogody")]
    public void IsRun_ShouldReturnFalse_WhenWeatherIsUnavailable(bool expected)
    {
        // Arrange
        TriggerWeather triggerWeather = CreateTrigger(WeatherType.Default, "-50;60;0;12");
        PlanDayParameters planDay = new PlanDayParameters();
        // Act
        bool result = triggerWeather.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    private static TriggerWeather CreateTrigger(WeatherType type, string data, bool negation = false)
    {
        TriggerDM triggerTest = new TriggerDM();
        triggerTest.SubType = (int)type;
        triggerTest.Data = data;
        triggerTest.Negation = negation;
        return new TriggerWeather(triggerTest);
    }
    private static PlanDayParameters CreateParameters(int temperature, ScaleWind wind, WeatherType weatherType = WeatherType.Default, RainLevel rain = RainLevel.NoneRain, SnowLevel snow = SnowLevel.NoneSnow)
    {
        PlanDayParameters planDay = new PlanDayParameters();
        planDay.Weather = new WeatherModel();
        planDay.Weather.Temperature = temperature;
        planDay.Weather.WeatherType = weatherType;
        planDay.Weather.WindPower = wind;
        planDay.Weather.RainFall = rain;
        planDay.Weather.SnowFall = snow;
        return planDay;
    }
}
