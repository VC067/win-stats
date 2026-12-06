using System.Globalization;
using StatsBar.Settings;

namespace StatsBar.Core;

public static class FormatText
{
    public static string Percent(double value)
    {
        var rounded = Math.Clamp(Math.Round(value), 0, 100);
        return $"{rounded:0}%";
    }

    public static string PercentOrDash(double value, bool available)
    {
        return available ? Percent(value) : "--";
    }

    public static string Bytes(ulong bytes)
    {
        var gigabytes = bytes / 1024d / 1024d / 1024d;
        if (gigabytes >= 1)
            return $"{gigabytes:0.0} GB";

        var megabytes = bytes / 1024d / 1024d;
        return $"{megabytes:0} MB";
    }

    public static string Rate(double bytesPerSecond)
    {
        // Units switch at 1000 and values of 100+ drop the decimal, so a rate never
        // grows past three digits plus unit ("999 KB/s", "99.9 MB/s"). The taskbar
        // reserves that width up front so the strip does not shift as rates change.
        if (bytesPerSecond < 0 || double.IsNaN(bytesPerSecond))
            bytesPerSecond = 0;
        if (Math.Round(bytesPerSecond) < 1000)
            return $"{bytesPerSecond:0} B/s";

        var value = bytesPerSecond / 1024d;
        foreach (var unit in RateUnits)
        {
            if (Math.Round(value) < 1000 || unit == RateUnits[^1])
                return Math.Round(value, 1) >= 100 ? $"{value:0} {unit}" : $"{value:0.0} {unit}";
            value /= 1024d;
        }

        return $"{value:0} {RateUnits[^1]}";
    }

    private static readonly string[] RateUnits = ["KB/s", "MB/s", "GB/s"];

    /// <summary>The widest strings <see cref="Rate"/> can produce below 1000 GB/s.</summary>
    public static readonly string[] WidestRates = ["999 B/s", "999 KB/s", "99.9 KB/s", "999 MB/s", "99.9 MB/s", "999 GB/s", "99.9 GB/s"];

    public static bool IsRate(string? text)
    {
        return text != null && text.EndsWith("/s", StringComparison.Ordinal);
    }

    public static string Frequency(double mhz)
    {
        if (mhz <= 0 || double.IsNaN(mhz))
            return "--";
        if (mhz >= 1000)
            return $"{mhz / 1000d:0.00} GHz";
        return $"{mhz:0} MHz";
    }

    public static string Uptime(TimeSpan uptime)
    {
        if (uptime < TimeSpan.Zero)
            uptime = TimeSpan.Zero;
        if (uptime.TotalDays >= 1)
            return $"{(int)uptime.TotalDays}d {uptime.Hours}h";
        if (uptime.TotalHours >= 1)
            return $"{(int)uptime.TotalHours}h {uptime.Minutes}m";
        return $"{uptime.Minutes}m";
    }

    public static string Temperature(double? celsius, TemperatureUnit unit)
    {
        if (celsius == null || double.IsNaN(celsius.Value))
            return "--";
        var value = unit == TemperatureUnit.Fahrenheit ? celsius.Value * 9d / 5d + 32d : celsius.Value;
        var suffix = unit == TemperatureUnit.Fahrenheit ? "F" : "C";
        return $"{Math.Round(value):0}°{suffix}";
    }

    public static string PeakTime(DateTimeOffset at, DateTimeOffset now)
    {
        var local = at.ToLocalTime();
        var today = now.ToLocalTime().Date;
        return local.Date == today
            ? local.ToString("HH:mm", CultureInfo.InvariantCulture)
            : local.ToString("MMM d, HH:mm", CultureInfo.InvariantCulture);
    }

    public static string Watts(double? watts)
    {
        if (watts == null || double.IsNaN(watts.Value))
            return "--";
        return $"{watts.Value:0.0} W";
    }

    public static string OrDash(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? "--" : value;
    }
}
