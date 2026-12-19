using System.Globalization;
using LunaShell.App.Commands;

namespace LunaShell.App.ViewModels;

public sealed record CalendarDay(string Label, bool InMonth, bool IsToday);

public sealed class CalendarViewModel : ObservableObject
{
    private DateTime month = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private readonly CultureInfo culture = CultureInfo.CurrentCulture;
    public string Heading => month.ToString("Y", culture);
    public string[] Weekdays => Enumerable.Range(0, 7)
        .Select(i => culture.DateTimeFormat.GetAbbreviatedDayName((DayOfWeek)(((int)culture.DateTimeFormat.FirstDayOfWeek + i) % 7)))
        .ToArray();
    public CalendarDay[] Days
    {
        get
        {
            int offset = ((int)month.DayOfWeek - (int)culture.DateTimeFormat.FirstDayOfWeek + 7) % 7;
            DateTime start = month.AddDays(-offset);
            return Enumerable.Range(0, 42).Select(i => start.AddDays(i))
                .Select(d => new CalendarDay(d.Day.ToString(culture), d.Month == month.Month, d == DateTime.Today)).ToArray();
        }
    }
    public RelayCommand Previous { get; }
    public RelayCommand Next { get; }
    public CalendarViewModel()
    {
        Previous = new(() => Change(-1));
        Next = new(() => Change(1));
    }
    private void Change(int delta)
    {
        month = month.AddMonths(delta);
        Notify(nameof(Heading)); Notify(nameof(Days));
    }
}
