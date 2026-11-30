namespace AssistantLogic.Tests;
using AssistantDatabase.Model;
using AssistantLogic.Model;
using AssistantLogic.Triggers.Time;
using AssistantLogic.Triggers.TriggersTime;

[TestClass]
public sealed class TriggerTimeTest
{
    [DataTestMethod] 
    [DataRow(TriggerWeekDayType.Monday, 2026, 10, 26, true)]
    [DataRow(TriggerWeekDayType.Tuesday, 2026, 10, 27, true)]
    [DataRow(TriggerWeekDayType.Wednesday, 2026, 10, 28, true)]
    [DataRow(TriggerWeekDayType.Thursday, 2026, 10, 29, true)]
    [DataRow(TriggerWeekDayType.Friday, 2026, 10, 30, true)]
    [DataRow(TriggerWeekDayType.Saturday, 2026, 10, 31, true)]
    [DataRow(TriggerWeekDayType.Sunday, 2026, 11, 1, true)]
    [DataRow(TriggerWeekDayType.Monday, 2006, 10, 26, false)]
    [DataRow(TriggerWeekDayType.Tuesday, 2006, 10, 27, false)]
    [DataRow(TriggerWeekDayType.Wednesday, 2006, 10, 28, false)]
    [DataRow(TriggerWeekDayType.Thursday, 2006, 10, 29, false)]
    [DataRow(TriggerWeekDayType.Friday, 2006, 10, 30, false)]
    [DataRow(TriggerWeekDayType.None, 2003, 1, 3, false)]
    public void IsRun_ShouldMatchWeekDay(TriggerWeekDayType triggerDay, int year, int month, int day, bool expected)
    {
        // Arrange
        TriggerTime triggerTime = CreateTrigger(TriggerTimeType.WeekDay, ((int)triggerDay).ToString());
        PlanDayParameters planDay = CreateParameters(year, month, day);
        // Act
        bool result = triggerTime.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow(2026, 10, 26, true, DisplayName = "poniedziałek")]
    [DataRow(2026, 10, 27, true, DisplayName = "wtorek")]
    [DataRow(2026, 10, 28, true, DisplayName = "środa")]
    [DataRow(2026, 10, 29, true, DisplayName = "czwartek")]
    [DataRow(2026, 10, 30, true, DisplayName = "piątek")]
    [DataRow(2026, 10, 31, false, DisplayName = "sobota")]
    [DataRow(2026, 11, 1, false, DisplayName = "niedziela")]
    public void IsRun_ShouldMatchWorkingDay(int year, int month, int day, bool expected)
    {
        // Arrange
        TriggerTime triggerTime = CreateTrigger(TriggerTimeType.WorkingDay);
        PlanDayParameters planDay = CreateParameters(year, month, day);
        // Act
        bool result = triggerTime.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow(2026, 10, 26, false, DisplayName = "poniedziałek")]
    [DataRow(2026, 10, 27, false, DisplayName = "wtorek")]
    [DataRow(2026, 10, 28, false, DisplayName = "środa")]
    [DataRow(2026, 10, 29, false, DisplayName = "czwartek")]
    [DataRow(2026, 10, 30, false, DisplayName = "piątek")]
    [DataRow(2026, 10, 31, true, DisplayName = "sobota")]
    [DataRow(2026, 11, 1, true, DisplayName = "niedziela")]
    public void IsRun_ShouldMatchWeekend(int year, int month, int day, bool expected)
    {
        // Arrange
        TriggerTime triggerTime = CreateTrigger(TriggerTimeType.Weekend);
        PlanDayParameters planDay = CreateParameters(year, month, day);
        // Act
        bool result = triggerTime.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow("26.10.2026 00:00:00", 2026, 10, 26, true, DisplayName = "ten sam dzień")]
    [DataRow("26.10.2026 00:00:00", 2026, 10, 27, false, DisplayName = "dzień później")]
    [DataRow("26.10.2026 00:00:00", 2026, 10, 25, false, DisplayName = "dzień wcześniej")]
    [DataRow("26.10.2026 14:30:00", 2026, 10, 26, false, DisplayName = "ten sam dzień, godzina 14:30 (to nie jest wymaganie)")]
    public void IsRun_ShouldMatchSelectedDate(string triggerData, int year, int month, int day, bool expected)
    {
        // Arrange
        TriggerTime triggerTime = CreateTrigger(TriggerTimeType.Data, triggerData);
        PlanDayParameters planDay = CreateParameters(year, month, day);
        // Act
        bool result = triggerTime.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow("26.10.2026 00:00:00;28.10.2026 00:00:00", 2026, 10, 25, false, DisplayName = "dzień przed początkiem")]
    [DataRow("26.10.2026 00:00:00;28.10.2026 00:00:00", 2026, 10, 26, true, DisplayName = "pierwszy dzień (granica)")]
    [DataRow("26.10.2026 00:00:00;28.10.2026 00:00:00", 2026, 10, 27, true, DisplayName = "środek")]
    [DataRow("26.10.2026 00:00:00;28.10.2026 00:00:00", 2026, 10, 28, true, DisplayName = "ostatni dzień (granica, Description mówi “włącznie”)")]
    [DataRow("26.10.2026 00:00:00;28.10.2026 00:00:00", 2026, 10, 29, false, DisplayName = "dzień po końcu")]
    public void IsRun_ShouldMatchDateRange(string triggerData, int year, int month, int day, bool expected)
    {
        // Arrange
        TriggerTime triggerTime = CreateTrigger(TriggerTimeType.DateRange, triggerData);
        PlanDayParameters planDay = CreateParameters(year, month, day);
        // Act
        bool result = triggerTime.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    /*[DataRow(TriggerTimeType.Weekend, 2026, 10, 31, true, false, DisplayName = "sobota, bez negacji")]
    [DataRow(TriggerTimeType.Weekend, 2026, 10, 31, true, true, DisplayName = "sobota, z negacją")]
    [DataRow(TriggerTimeType.Weekend, 2026, 10, 26, false, false, DisplayName = "poniedziałek, bez negacji")]*/
    [DataRow(TriggerTimeType.Weekend, 2026, 10, 26, false, true, DisplayName = "poniedziałek, z negacją")]
    public void IsRun_ShouldIgnoreNegationFlag_WhenTriggerIsNegated(TriggerTimeType type, int year, int month, int day, bool expected, bool negation)
    {
        // Arrange
        TriggerTime triggerTime = CreateTrigger(type, null, negation);
        PlanDayParameters planDay = CreateParameters(year, month, day);
        // Act
        bool result = triggerTime.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [DataTestMethod]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryDay, 2026, 10, 25, false, DisplayName = "codziennie: przed startem")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryDay, 2026, 10, 26, true, DisplayName = "codziennie: pierwszy dzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryDay, 2026, 10, 30, true, DisplayName = "codziennie: piąty dzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoDays, 2026, 10, 26, true, DisplayName = "co 2 dni: taki sam dzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoDays, 2026, 10, 27, false, DisplayName = "co 2 dni: pierwszy dzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoDays, 2026, 10, 28, true, DisplayName = "co 2 dni: drugi dzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoDays, 2026, 10, 29, false, DisplayName = "co 2 dni: trzeci dzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryThreeDays, 2026, 10, 29, true, DisplayName = "co 3 dni: czwarty dzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryThreeDays, 2026, 10, 28, false, DisplayName = "co 3 dni: trzeci dzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryThreeDays, 2026, 11, 1, true, DisplayName = "co 3 dni: siódmy dzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoWeeks, 2026, 11, 9, true, DisplayName = "co 2 tygodnie: trzeci tydzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoWeeks, 2026, 11, 2, false, DisplayName = "co 2 tygodnie: drugi tydzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoWeeks, 2026, 11, 23, true, DisplayName = "co 2 tygodnie: piąty tydzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryThreeWeeks, 2026, 11, 16, true, DisplayName = "co 3 tygodnie: czwarty tydzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryThreeWeeks, 2026, 11, 9, false, DisplayName = "co 3 tygodnie: trzeci tydzień")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 11, 26, true, DisplayName = "co miesiąc: drugi miesiąc")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 12, 26, true, DisplayName = "co miesiąc: trzeci miesiąc")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 11, 27, false, DisplayName = "co miesiąc: trzeci miesiąc po jednym dniu")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoMonths, 2026, 12, 26, true, DisplayName = "co 2 miesiące: trzeci miesiąc")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoMonths, 2026, 11, 26, false, DisplayName = "co 2 miesiące: drugi miesiąc")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryThreeMonths, 2027, 1, 26, true, DisplayName = "co 3 miesiące: czwarty miesiąc")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryThreeMonths, 2026, 12, 26, false, DisplayName = "co 3 miesiące: trzeci miesiąc")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryYear, 2027, 10, 26, true, DisplayName = "co rok: drugi rok")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryYear, 2028, 10, 26, true, DisplayName = "co rok: trzeci rok")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryYear, 2027, 4, 26, false, DisplayName = "co rok: pół roku")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.Every2Years, 2027, 10, 26, false, DisplayName = "co 2 lata: drugi rok")]
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.Every2Years, 2028, 10, 26, true, DisplayName = "co 2 lata: trzeci rok")]
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryMaundyThursday, 2026, 4, 2, true, DisplayName = "wielki czwartek 2026")]
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryGoodFriday, 2026, 4, 3, true, DisplayName = "wielki piątek 2026")]
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryHolySaturday, 2026, 4, 4, true, DisplayName = "wielka sobota 2026")]
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryEasterDay, 2026, 4, 5, true, DisplayName = "wielkanoc 2026")]
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryEasterMonday, 2026, 4, 6, true, DisplayName = "poniedziałek wielkanocny 2026")]
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryEasterDay, 2026, 4, 4, false, DisplayName = "wielkanoc 2026 fałsz")]
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.None, 2026, 4, 6, false, DisplayName = "nieznany typ")]
    [DataRow("31.01.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 3, 31, true, DisplayName = "dryf z 31 stycznia")]
    [DataRow("31.01.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 3, 28, false, DisplayName = "dryf z 31 stycznia 2")]
    [DataRow("29.02.2024 00:00:00", TriggerDateIntervalType.EveryYear, 2028, 2, 29, true, DisplayName = "dryf z 29 lutego")]
    [DataRow("26.10.2026 14:30:00", TriggerDateIntervalType.EveryTwoDays, 2026, 10, 28, true, DisplayName = "pokaz z godziną (to nie jest wymaganie)")]
    [DataRow("31.01.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 2, 28, true, DisplayName = "31.01.2026\tEveryMonth\t        28.02.2026\ttrue\t    zielony")]
    [DataRow("31.01.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 3, 31, true, DisplayName = "31.01.2026\tEveryMonth\t        31.03.2026\ttrue\t    czerwony")]
    [DataRow("31.01.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 4, 30, true, DisplayName = "31.01.2026\tEveryMonth\t        30.04.2026\ttrue\t    czerwony")]
    [DataRow("31.01.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 3, 28, false, DisplayName = "31.01.2026\tEveryMonth\t        28.03.2026\tfalse\t    czerwony")]
    [DataRow("31.01.2028 00:00:00", TriggerDateIntervalType.EveryMonth, 2028, 2, 29, true, DisplayName = "31.01.2028\tEveryMonth\t        29.02.2028\ttrue\t    zielony")]
    [DataRow("30.01.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 3, 30, true, DisplayName = "30.01.2026\tEveryMonth\t        30.03.2026\ttrue\t    czerwony")]
    [DataRow("29.01.2026 00:00:00", TriggerDateIntervalType.EveryMonth, 2026, 3, 29, true, DisplayName = "29.01.2026\tEveryMonth\t        29.03.2026\ttrue\t    czerwony")]
    [DataRow("31.10.2026 00:00:00", TriggerDateIntervalType.EveryTwoMonths, 2027, 4, 30, true, DisplayName = "31.10.2026\tEveryTwoMonths\t    30.04.2027\ttrue\t    czerwony")]
    [DataRow("31.08.2026 00:00:00", TriggerDateIntervalType.EveryThreeMonths, 2027, 5, 31, true, DisplayName = "31.08.2026\tEveryThreeMonths\t31.05.2027\ttrue\t    czerwony")]
    [DataRow("29.02.2024 00:00:00", TriggerDateIntervalType.EveryYear, 2028, 2, 29, true, DisplayName = "29.02.2024\tEveryYear\t        29.02.2028\ttrue\t    czerwony")]
    [DataRow("29.02.2024 00:00:00", TriggerDateIntervalType.Every2Years, 2028, 2, 29, true, DisplayName = "29.02.2024\tEvery2Years\t        29.02.2028\ttrue\t    czerwony")]
    public void IsRun_ShouldMatchDateInterval(string startDate, TriggerDateIntervalType interval, int year, int month, int day, bool expected)
    {
        // Arrange
        TriggerTime triggerTime = CreateTrigger(TriggerTimeType.DateInterval, startDate+";"+((int)interval).ToString());
        PlanDayParameters planDay = CreateParameters(year, month, day);
        // Act
        bool result = triggerTime.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    [Timeout(3000)]
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryEasterDay, 2026, 4, 6, false, DisplayName = "dzień po Wielkanocy")]
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryEasterDay, 2027, 3, 28, true, DisplayName = "Wielkanoc następnego roku")]  
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryEasterDay, 2028, 4, 16, true, DisplayName = "kolejny rok, wielkanoc w kwietniu")]  
    [DataRow("10.04.2026 00:00:00", TriggerDateIntervalType.EveryEasterDay, 2026, 4, 5, false, DisplayName = "Wielkanoc przed startem")]  
    [DataRow("10.04.2026 00:00:00", TriggerDateIntervalType.EveryEasterDay, 2027, 3, 28, true, DisplayName = "pierwsza Wielkanoc po starcie")]  
    [DataRow("26.10.2026 00:00:00", TriggerDateIntervalType.EveryEasterDay, 2026, 10, 26, false, DisplayName = "dzień startu, który nie jest świętem")] 
    [DataRow("01.01.2026 00:00:00", TriggerDateIntervalType.EveryGoodFriday, 2027, 3, 26, true, DisplayName = "inne przesunięcie w innym roku")]
    public void IsRun_ShouldMatchDateIntervalForEasterDays(string startDate, TriggerDateIntervalType interval, int year, int month, int day, bool expected)
    {
        // Arrange
        TriggerTime triggerTime = CreateTrigger(TriggerTimeType.DateInterval, startDate + ";" + ((int)interval).ToString());
        PlanDayParameters planDay = CreateParameters(year, month, day);
        // Act
        bool result = triggerTime.IsRun(planDay);
        // Assert
        Assert.AreEqual(expected, result);
    }
    private static TriggerTime CreateTrigger(TriggerTimeType type, string? data = null, bool negation = false)
    {
        TriggerDM triggerTest = new TriggerDM();
        triggerTest.SubType = (int)type;
        triggerTest.Data = data;
        triggerTest.Negation = negation;
        return new TriggerTime(triggerTest);
    }
    private static PlanDayParameters CreateParameters(int year, int month, int day)
    {
        PlanDayParameters planDay = new PlanDayParameters();
        planDay.CurrentDate = new DateTime(year, month, day);
        return planDay;
    }
}
