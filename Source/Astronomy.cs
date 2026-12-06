using System;

namespace WorldClock
{
    internal sealed class MoonInfo
    {
        internal double AgeDays;
        internal double Fraction;
        internal double Illumination;
        internal int PhaseIndex;
    }

    internal static class Astronomy
    {
        private const double Deg2Rad = Math.PI / 180.0;
        private const double Rad2Deg = 180.0 / Math.PI;
        private const double SynodicMonth = 29.530588853;
        private static readonly DateTime KnownNewMoon = new DateTime(2000, 1, 6, 18, 14, 0, DateTimeKind.Utc);
        private static readonly DateTime JulianEpoch = new DateTime(2000, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        private static double SinDeg(double degrees)
        {
            return Math.Sin(degrees * Deg2Rad);
        }

        private static double CosDeg(double degrees)
        {
            return Math.Cos(degrees * Deg2Rad);
        }

        private static double Normalize(double degrees)
        {
            double value = degrees % 360.0;
            if (value < 0)
            {
                value += 360.0;
            }
            return value;
        }

        internal static bool TryGetSunTimes(DateTime localDate, double latitude, double longitude,
            out DateTime sunriseUtc, out DateTime sunsetUtc)
        {
            sunriseUtc = DateTime.MinValue;
            sunsetUtc = DateTime.MinValue;

            if (latitude < -89.5 || latitude > 89.5)
            {
                return false;
            }

            double n = Math.Floor((localDate.Date - new DateTime(2000, 1, 1)).TotalDays + 0.5) + 0.0008;
            double jStar = n - longitude / 360.0;
            double meanAnomaly = Normalize(357.5291 + 0.98560028 * jStar);
            double center = 1.9148 * SinDeg(meanAnomaly) +
                            0.02 * SinDeg(2.0 * meanAnomaly) +
                            0.0003 * SinDeg(3.0 * meanAnomaly);
            double eclipticLongitude = Normalize(meanAnomaly + center + 180.0 + 102.9372);
            double transit = 2451545.0 + jStar +
                             0.0053 * SinDeg(meanAnomaly) -
                             0.0069 * SinDeg(2.0 * eclipticLongitude);
            double sinDeclination = SinDeg(eclipticLongitude) * SinDeg(23.4397);
            double cosDeclination = Math.Sqrt(Math.Max(0.0, 1.0 - sinDeclination * sinDeclination));
            double denominator = CosDeg(latitude) * cosDeclination;
            if (Math.Abs(denominator) < 0.0000001)
            {
                return false;
            }

            double cosHourAngle = (SinDeg(-0.833) - SinDeg(latitude) * sinDeclination) / denominator;
            if (cosHourAngle < -1.0 || cosHourAngle > 1.0)
            {
                // Polar day or polar night: there is no sunrise/sunset on this date.
                return false;
            }

            double hourAngle = Math.Acos(cosHourAngle) * Rad2Deg;
            sunriseUtc = FromJulian(transit - hourAngle / 360.0);
            sunsetUtc = FromJulian(transit + hourAngle / 360.0);
            return true;
        }

        private static DateTime FromJulian(double julian)
        {
            return JulianEpoch.AddDays(julian - 2451545.0);
        }

        internal static MoonInfo GetMoonInfo(DateTime utc)
        {
            double days = (utc - KnownNewMoon).TotalDays;
            double age = days - SynodicMonth * Math.Floor(days / SynodicMonth);
            if (age < 0)
            {
                age += SynodicMonth;
            }

            MoonInfo info = new MoonInfo();
            info.AgeDays = age;
            info.Fraction = age / SynodicMonth;
            info.Illumination = (1.0 - Math.Cos(2.0 * Math.PI * info.Fraction)) / 2.0;
            info.PhaseIndex = ((int)Math.Round(info.Fraction * 8.0)) % 8;
            return info;
        }

        internal static string GetMoonPhaseName(MoonInfo info, bool german)
        {
            string[] english =
            {
                "New Moon", "Waxing Crescent", "First Quarter", "Waxing Gibbous",
                "Full Moon", "Waning Gibbous", "Last Quarter", "Waning Crescent"
            };
            string[] deutsch =
            {
                "Neumond", "zunehmende Sichel", "erstes Viertel", "zunehmender Mond",
                "Vollmond", "abnehmender Mond", "letztes Viertel", "abnehmende Sichel"
            };
            int index = info.PhaseIndex;
            if (index < 0 || index > 7)
            {
                index = 0;
            }
            return german ? deutsch[index] : english[index];
        }

        internal static bool TryGetDaylightTransitions(TimeZoneInfo zone, int year,
            out DateTime start, out DateTime end)
        {
            start = DateTime.MinValue;
            end = DateTime.MinValue;
            if (zone == null)
            {
                return false;
            }

            try
            {
                TimeZoneInfo.AdjustmentRule[] rules = zone.GetAdjustmentRules();
                foreach (TimeZoneInfo.AdjustmentRule rule in rules)
                {
                    if (year < rule.DateStart.Year || year > rule.DateEnd.Year)
                    {
                        continue;
                    }

                    DateTime ruleStart = TransitionDate(rule.DaylightTransitionStart, year);
                    DateTime ruleEnd = TransitionDate(rule.DaylightTransitionEnd, year);
                    if (ruleStart == DateTime.MinValue || ruleEnd == DateTime.MinValue)
                    {
                        continue;
                    }

                    start = ruleStart;
                    end = ruleEnd;
                    return true;
                }
            }
            catch
            {
            }

            return false;
        }

        private static DateTime TransitionDate(TimeZoneInfo.TransitionTime transition, int year)
        {
            if (transition.Month < 1 || transition.Month > 12)
            {
                return DateTime.MinValue;
            }

            int day;
            if (transition.IsFixedDateRule)
            {
                day = transition.Day;
            }
            else
            {
                DateTime first = new DateTime(year, transition.Month, 1);
                int offset = ((int)transition.DayOfWeek - (int)first.DayOfWeek + 7) % 7;
                day = 1 + offset + (transition.Week - 1) * 7;
                int daysInMonth = DateTime.DaysInMonth(year, transition.Month);
                while (day > daysInMonth)
                {
                    day -= 7;
                }
            }

            int maxDay = DateTime.DaysInMonth(year, transition.Month);
            if (day < 1 || day > maxDay)
            {
                return DateTime.MinValue;
            }

            return new DateTime(year, transition.Month, day).Add(transition.TimeOfDay.TimeOfDay);
        }
    }
}
