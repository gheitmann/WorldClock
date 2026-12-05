using System;
using System.Collections.Generic;
using System.IO;
using MediaPortal.Profile;

namespace WorldClock
{
    internal sealed class ClockLocation
    {
        internal string City { get; set; }
        internal string TimeZoneId { get; set; }

        internal ClockLocation(string city, string timeZoneId)
        {
            City = city;
            TimeZoneId = timeZoneId;
        }
    }

    internal sealed class WorldClockSettings
    {
        private const string Section = "WorldClock";

        internal List<ClockLocation> Locations { get; set; }
        internal bool Use24Hour { get; set; }
        internal bool ShowSeconds { get; set; }
        internal bool ShowDate { get; set; }

        internal WorldClockSettings()
        {
            Locations = new List<ClockLocation>();
            Use24Hour = true;
            ShowSeconds = false;
            ShowDate = true;
        }

        internal static WorldClockSettings CreateDefault()
        {
            WorldClockSettings settings = new WorldClockSettings();
            settings.Locations.Add(new ClockLocation("Berlin", "W. Europe Standard Time"));
            settings.Locations.Add(new ClockLocation("London", "GMT Standard Time"));
            settings.Locations.Add(new ClockLocation("New York", "Eastern Standard Time"));
            settings.Locations.Add(new ClockLocation("Los Angeles", "Pacific Standard Time"));
            settings.Locations.Add(new ClockLocation("Tokyo", "Tokyo Standard Time"));
            return settings;
        }

        internal static WorldClockSettings Load()
        {
            WorldClockSettings settings = CreateDefault();
            try
            {
                using (Settings reader = new MPSettings())
                {
                    string stored = reader.GetValueAsString(Section, "locations", string.Empty);
                    if (!string.IsNullOrEmpty(stored))
                    {
                        List<ClockLocation> parsed = new List<ClockLocation>();
                        foreach (string entry in stored.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            string[] parts = entry.Split(new[] { '|' }, 2);
                            if (parts.Length == 2 && !string.IsNullOrEmpty(parts[0]) && !string.IsNullOrEmpty(parts[1]))
                            {
                                parsed.Add(new ClockLocation(parts[0], parts[1]));
                            }
                        }
                        if (parsed.Count > 0)
                        {
                            settings.Locations = parsed;
                        }
                    }
                    settings.Use24Hour = reader.GetValueAsBool(Section, "use24Hour", settings.Use24Hour);
                    settings.ShowSeconds = reader.GetValueAsBool(Section, "showSeconds", settings.ShowSeconds);
                    settings.ShowDate = reader.GetValueAsBool(Section, "showDate", settings.ShowDate);
                }
            }
            catch
            {
                // Defaults are already populated.
            }
            return settings;
        }

        internal void Save()
        {
            List<string> entries = new List<string>();
            foreach (ClockLocation location in Locations)
            {
                entries.Add(location.City.Replace(";", " ").Replace("|", " ") + "|" + location.TimeZoneId);
            }

            using (Settings writer = new MPSettings())
            {
                writer.SetValue(Section, "locations", string.Join(";", entries.ToArray()));
                writer.SetValueAsBool(Section, "use24Hour", Use24Hour);
                writer.SetValueAsBool(Section, "showSeconds", ShowSeconds);
                writer.SetValueAsBool(Section, "showDate", ShowDate);
            }
        }
    }
}
