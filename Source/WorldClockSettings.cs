using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using MediaPortal.Profile;

namespace WorldClock
{
    public enum ClockFaceType
    {
        Analog = 0,
        Digital = 1,
        Text = 2,
        Binary = 3,
        Dice = 4,
        Enigma = 5,
        Tron = 6
    }

    public sealed class ClockLocation
    {
        public string City { get; set; }
        public string TimeZoneId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public ClockLocation()
        {
            City = string.Empty;
            TimeZoneId = "UTC";
        }

        public ClockLocation(string city, string timeZoneId, double latitude, double longitude)
        {
            City = city;
            TimeZoneId = timeZoneId;
            Latitude = latitude;
            Longitude = longitude;
        }

        public ClockLocation Clone()
        {
            return new ClockLocation(City, TimeZoneId, Latitude, Longitude);
        }

        public TimeZoneInfo ResolveTimeZone()
        {
            try
            {
                if (!string.IsNullOrEmpty(TimeZoneId))
                {
                    return TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
                }
            }
            catch
            {
            }
            return TimeZoneInfo.Local;
        }

        public string CoordinatesText()
        {
            string latitude = Math.Abs(Latitude).ToString("0.00", CultureInfo.InvariantCulture) +
                              (Latitude < 0 ? "\u00B0 S" : "\u00B0 N");
            string longitude = Math.Abs(Longitude).ToString("0.00", CultureInfo.InvariantCulture) +
                               (Longitude < 0 ? "\u00B0 W" : "\u00B0 E");
            return latitude + ", " + longitude;
        }
    }

    public sealed class ClockProfile
    {
        public string Name { get; set; }
        public List<ClockLocation> Locations { get; set; }
        public ClockFaceType FaceType { get; set; }
        public bool Use24Hour { get; set; }
        public bool ShowSeconds { get; set; }
        public bool ShowDate { get; set; }
        public bool ShowAstronomy { get; set; }
        public bool Chime { get; set; }

        public ClockProfile()
        {
            Name = "Default";
            Locations = new List<ClockLocation>();
            FaceType = ClockFaceType.Analog;
            Use24Hour = true;
            ShowSeconds = true;
            ShowDate = true;
            ShowAstronomy = true;
            Chime = false;
        }

        public static ClockProfile CreateDefault(string name)
        {
            ClockProfile profile = new ClockProfile();
            profile.Name = name;
            profile.Locations.Add(new ClockLocation("Berlin", "W. Europe Standard Time", 52.5200, 13.4050));
            profile.Locations.Add(new ClockLocation("London", "GMT Standard Time", 51.5074, -0.1278));
            profile.Locations.Add(new ClockLocation("New York", "Eastern Standard Time", 40.7128, -74.0060));
            profile.Locations.Add(new ClockLocation("Los Angeles", "Pacific Standard Time", 34.0522, -118.2437));
            profile.Locations.Add(new ClockLocation("Tokyo", "Tokyo Standard Time", 35.6895, 139.6917));
            return profile;
        }

        public ClockProfile Clone()
        {
            ClockProfile copy = new ClockProfile();
            copy.Name = Name;
            copy.FaceType = FaceType;
            copy.Use24Hour = Use24Hour;
            copy.ShowSeconds = ShowSeconds;
            copy.ShowDate = ShowDate;
            copy.ShowAstronomy = ShowAstronomy;
            copy.Chime = Chime;
            copy.Locations = new List<ClockLocation>();
            foreach (ClockLocation location in Locations)
            {
                copy.Locations.Add(location.Clone());
            }
            return copy;
        }

        public void Normalize()
        {
            if (string.IsNullOrEmpty(Name))
            {
                Name = "Default";
            }
            if (Locations == null)
            {
                Locations = new List<ClockLocation>();
            }
            while (Locations.Count > 7)
            {
                Locations.RemoveAt(Locations.Count - 1);
            }
            if (Locations.Count == 0)
            {
                Locations.Add(new ClockLocation("Berlin", "W. Europe Standard Time", 52.5200, 13.4050));
            }
            if (FaceType < ClockFaceType.Analog || FaceType > ClockFaceType.Tron)
            {
                FaceType = ClockFaceType.Analog;
            }
        }
    }

    public sealed class WorldClockSettings
    {
        private const string Section = "WorldClock";
        private const string ProfilesKey = "profiles";
        private const string ActiveProfileKey = "activeProfile";

        public List<ClockProfile> Profiles { get; set; }
        public int ActiveProfileIndex { get; set; }

        [XmlIgnore]
        public ClockProfile ActiveProfile
        {
            get
            {
                Normalize();
                if (ActiveProfileIndex < 0 || ActiveProfileIndex >= Profiles.Count)
                {
                    ActiveProfileIndex = 0;
                }
                return Profiles[ActiveProfileIndex];
            }
        }

        public WorldClockSettings()
        {
            Profiles = new List<ClockProfile>();
            ActiveProfileIndex = 0;
        }

        public void Normalize()
        {
            if (Profiles == null)
            {
                Profiles = new List<ClockProfile>();
            }
            if (Profiles.Count == 0)
            {
                Profiles.Add(ClockProfile.CreateDefault("Default"));
            }
            foreach (ClockProfile profile in Profiles)
            {
                profile.Normalize();
            }
            if (ActiveProfileIndex < 0 || ActiveProfileIndex >= Profiles.Count)
            {
                ActiveProfileIndex = 0;
            }
        }

        public static WorldClockSettings CreateDefault()
        {
            WorldClockSettings settings = new WorldClockSettings();
            settings.Profiles.Add(ClockProfile.CreateDefault("Home"));
            ClockProfile world = new ClockProfile();
            world.Name = "World";
            world.FaceType = ClockFaceType.Digital;
            world.Locations.Clear();
            world.Locations.Add(new ClockLocation("Berlin", "W. Europe Standard Time", 52.5200, 13.4050));
            world.Locations.Add(new ClockLocation("Moscow", "Russian Standard Time", 55.7558, 37.6173));
            world.Locations.Add(new ClockLocation("Dubai", "Arabian Standard Time", 25.2048, 55.2708));
            world.Locations.Add(new ClockLocation("New Delhi", "India Standard Time", 28.6139, 77.2090));
            world.Locations.Add(new ClockLocation("Singapore", "Singapore Standard Time", 1.3521, 103.8198));
            world.Locations.Add(new ClockLocation("Tokyo", "Tokyo Standard Time", 35.6895, 139.6917));
            world.Locations.Add(new ClockLocation("Sydney", "AUS Eastern Standard Time", -33.8688, 151.2093));
            settings.Profiles.Add(world);
            settings.ActiveProfileIndex = 0;
            return settings;
        }

        public static WorldClockSettings Load()
        {
            WorldClockSettings settings = null;
            try
            {
                using (Settings reader = new MPSettings())
                {
                    string encoded = reader.GetValueAsString(Section, ProfilesKey, string.Empty);
                    if (!string.IsNullOrEmpty(encoded))
                    {
                        settings = Deserialize(encoded);
                    }
                    if (settings != null)
                    {
                        settings.ActiveProfileIndex = reader.GetValueAsInt(Section, ActiveProfileKey, settings.ActiveProfileIndex);
                    }
                }
            }
            catch
            {
                settings = null;
            }

            if (settings == null || settings.Profiles == null || settings.Profiles.Count == 0)
            {
                settings = MigrateLegacySettings();
            }

            settings.Normalize();
            return settings;
        }

        private static WorldClockSettings MigrateLegacySettings()
        {
            WorldClockSettings settings = CreateDefault();
            try
            {
                using (Settings reader = new MPSettings())
                {
                    string stored = reader.GetValueAsString(Section, "locations", string.Empty);
                    if (string.IsNullOrEmpty(stored))
                    {
                        return settings;
                    }

                    ClockProfile profile = new ClockProfile();
                    profile.Name = "Migrated";
                    profile.Locations.Clear();
                    foreach (string entry in stored.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string[] parts = entry.Split(new[] { '|' }, 4);
                        if (parts.Length >= 2 && !string.IsNullOrEmpty(parts[0]) && !string.IsNullOrEmpty(parts[1]))
                        {
                            double lat = 0;
                            double lon = 0;
                            if (parts.Length >= 4)
                            {
                                double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out lat);
                                double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out lon);
                            }
                            profile.Locations.Add(new ClockLocation(parts[0], parts[1], lat, lon));
                        }
                    }

                    if (profile.Locations.Count == 0)
                    {
                        return settings;
                    }

                    profile.Use24Hour = reader.GetValueAsBool(Section, "use24Hour", true);
                    profile.ShowSeconds = reader.GetValueAsBool(Section, "showSeconds", true);
                    profile.ShowDate = reader.GetValueAsBool(Section, "showDate", true);
                    profile.Chime = reader.GetValueAsBool(Section, "chime", false);
                    string face = reader.GetValueAsString(Section, "clockType", "Analog");
                    try
                    {
                        profile.FaceType = (ClockFaceType)Enum.Parse(typeof(ClockFaceType), face, true);
                    }
                    catch
                    {
                        profile.FaceType = ClockFaceType.Analog;
                    }

                    settings.Profiles.Insert(0, profile);
                    settings.ActiveProfileIndex = 0;
                }
            }
            catch
            {
            }
            return settings;
        }

        public void Save()
        {
            Normalize();
            using (Settings writer = new MPSettings())
            {
                writer.SetValue(Section, ProfilesKey, Serialize(this));
                writer.SetValue(Section, ActiveProfileKey, ActiveProfileIndex.ToString(CultureInfo.InvariantCulture));
            }
        }

        private static string Serialize(WorldClockSettings settings)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(WorldClockSettings));
            using (MemoryStream stream = new MemoryStream())
            {
                serializer.Serialize(stream, settings);
                return Convert.ToBase64String(stream.ToArray());
            }
        }

        private static WorldClockSettings Deserialize(string encoded)
        {
            byte[] data = Convert.FromBase64String(encoded);
            XmlSerializer serializer = new XmlSerializer(typeof(WorldClockSettings));
            using (MemoryStream stream = new MemoryStream(data))
            {
                return (WorldClockSettings)serializer.Deserialize(stream);
            }
        }
    }
}
