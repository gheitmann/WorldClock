using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace WorldClock
{
    internal sealed class WorldClockSetupForm : Form
    {
        private readonly WorldClockSettings settings;
        private readonly ListBox profileList;
        private readonly TextBox nameBox;
        private readonly ComboBox faceBox;
        private readonly CheckBox hour24Box;
        private readonly CheckBox secondsBox;
        private readonly CheckBox dateBox;
        private readonly CheckBox astronomyBox;
        private readonly CheckBox chimeBox;
        private readonly ListBox locationList;
        private int currentProfileIndex;
        private bool loading;

        internal WorldClockSetupForm(WorldClockSettings settings)
        {
            this.settings = settings;
            settings.Normalize();
            currentProfileIndex = settings.ActiveProfileIndex;

            Text = "World Clock Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(820, 620);

            GroupBox profilesGroup = new GroupBox();
            profilesGroup.Text = "Profiles";
            profilesGroup.SetBounds(12, 10, 220, 560);
            Controls.Add(profilesGroup);

            profileList = new ListBox();
            profileList.SetBounds(12, 24, 196, 430);
            profileList.SelectedIndexChanged += delegate { OnProfileSelected(); };
            profilesGroup.Controls.Add(profileList);

            Button addProfile = new Button();
            addProfile.Text = "Add";
            addProfile.SetBounds(12, 464, 92, 28);
            addProfile.Click += delegate { AddProfile(); };
            profilesGroup.Controls.Add(addProfile);

            Button renameProfile = new Button();
            renameProfile.Text = "Rename";
            renameProfile.SetBounds(112, 464, 96, 28);
            renameProfile.Click += delegate { RenameProfile(); };
            profilesGroup.Controls.Add(renameProfile);

            Button duplicateProfile = new Button();
            duplicateProfile.Text = "Duplicate";
            duplicateProfile.SetBounds(12, 500, 92, 28);
            duplicateProfile.Click += delegate { DuplicateProfile(); };
            profilesGroup.Controls.Add(duplicateProfile);

            Button deleteProfile = new Button();
            deleteProfile.Text = "Delete";
            deleteProfile.SetBounds(112, 500, 96, 28);
            deleteProfile.Click += delegate { DeleteProfile(); };
            profilesGroup.Controls.Add(deleteProfile);

            GroupBox editorGroup = new GroupBox();
            editorGroup.Text = "Profile";
            editorGroup.SetBounds(244, 10, 564, 170);
            Controls.Add(editorGroup);

            Label nameLabel = new Label();
            nameLabel.Text = "Name:";
            nameLabel.SetBounds(14, 28, 50, 22);
            editorGroup.Controls.Add(nameLabel);

            nameBox = new TextBox();
            nameBox.SetBounds(68, 25, 200, 24);
            editorGroup.Controls.Add(nameBox);

            Label faceLabel = new Label();
            faceLabel.Text = "Clock face:";
            faceLabel.SetBounds(286, 28, 76, 22);
            editorGroup.Controls.Add(faceLabel);

            faceBox = new ComboBox();
            faceBox.DropDownStyle = ComboBoxStyle.DropDownList;
            faceBox.SetBounds(368, 25, 180, 24);
            editorGroup.Controls.Add(faceBox);
            faceBox.Items.Add(new FaceOption("Analog", ClockFaceType.Analog));
            faceBox.Items.Add(new FaceOption("Digital (seven segment)", ClockFaceType.Digital));
            faceBox.Items.Add(new FaceOption("Text / word clock", ClockFaceType.Text));
            faceBox.Items.Add(new FaceOption("Binary (BCD)", ClockFaceType.Binary));
            faceBox.Items.Add(new FaceOption("Dice", ClockFaceType.Dice));
            faceBox.Items.Add(new FaceOption("Enigma rotor", ClockFaceType.Enigma));
            faceBox.Items.Add(new FaceOption("Tron neon", ClockFaceType.Tron));

            hour24Box = new CheckBox();
            hour24Box.Text = "24-hour clock";
            hour24Box.SetBounds(14, 62, 160, 24);
            editorGroup.Controls.Add(hour24Box);

            secondsBox = new CheckBox();
            secondsBox.Text = "Show seconds";
            secondsBox.SetBounds(184, 62, 150, 24);
            editorGroup.Controls.Add(secondsBox);

            dateBox = new CheckBox();
            dateBox.Text = "Show date";
            dateBox.SetBounds(344, 62, 140, 24);
            editorGroup.Controls.Add(dateBox);

            astronomyBox = new CheckBox();
            astronomyBox.Text = "Sunrise, sunset, moon";
            astronomyBox.SetBounds(14, 94, 200, 24);
            editorGroup.Controls.Add(astronomyBox);

            chimeBox = new CheckBox();
            chimeBox.Text = "Hourly chime";
            chimeBox.SetBounds(224, 94, 150, 24);
            editorGroup.Controls.Add(chimeBox);

            Label hint = new Label();
            hint.Text = "The first location is the main clock. Up to six additional clocks follow.";
            hint.SetBounds(14, 126, 530, 22);
            hint.ForeColor = Color.DimGray;
            editorGroup.Controls.Add(hint);

            GroupBox locationsGroup = new GroupBox();
            locationsGroup.Text = "Locations (main clock first, maximum 7)";
            locationsGroup.SetBounds(244, 190, 564, 380);
            Controls.Add(locationsGroup);

            locationList = new ListBox();
            locationList.SetBounds(14, 26, 536, 286);
            locationList.DoubleClick += delegate { EditLocation(); };
            locationsGroup.Controls.Add(locationList);

            Button addLocation = new Button();
            addLocation.Text = "Add location";
            addLocation.SetBounds(14, 322, 120, 28);
            addLocation.Click += delegate { AddLocation(); };
            locationsGroup.Controls.Add(addLocation);

            Button editLocation = new Button();
            editLocation.Text = "Edit";
            editLocation.SetBounds(144, 322, 90, 28);
            editLocation.Click += delegate { EditLocation(); };
            locationsGroup.Controls.Add(editLocation);

            Button removeLocation = new Button();
            removeLocation.Text = "Remove";
            removeLocation.SetBounds(244, 322, 90, 28);
            removeLocation.Click += delegate { RemoveLocation(); };
            locationsGroup.Controls.Add(removeLocation);

            Button moveUp = new Button();
            moveUp.Text = "Up";
            moveUp.SetBounds(344, 322, 70, 28);
            moveUp.Click += delegate { MoveLocation(-1); };
            locationsGroup.Controls.Add(moveUp);

            Button moveDown = new Button();
            moveDown.Text = "Down";
            moveDown.SetBounds(424, 322, 70, 28);
            moveDown.Click += delegate { MoveLocation(1); };
            locationsGroup.Controls.Add(moveDown);

            Button ok = new Button();
            ok.Text = "OK";
            ok.SetBounds(612, 580, 90, 28);
            ok.Click += delegate { CommitAndClose(); };
            Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.SetBounds(712, 580, 90, 28);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;

            LoadProfiles();
        }

        private void LoadProfiles()
        {
            loading = true;
            profileList.Items.Clear();
            foreach (ClockProfile profile in settings.Profiles)
            {
                profileList.Items.Add(profile.Name);
            }
            if (currentProfileIndex < 0 || currentProfileIndex >= profileList.Items.Count)
            {
                currentProfileIndex = 0;
            }
            profileList.SelectedIndex = currentProfileIndex;
            LoadProfile(currentProfileIndex);
            loading = false;
        }

        private void OnProfileSelected()
        {
            if (loading)
            {
                return;
            }
            int selected = profileList.SelectedIndex;
            if (selected < 0 || selected == currentProfileIndex)
            {
                return;
            }
            CommitEditor();
            currentProfileIndex = selected;
            LoadProfile(currentProfileIndex);
        }

        private void LoadProfile(int index)
        {
            loading = true;
            ClockProfile profile = settings.Profiles[index];
            nameBox.Text = profile.Name;
            SelectFace(profile.FaceType);
            hour24Box.Checked = profile.Use24Hour;
            secondsBox.Checked = profile.ShowSeconds;
            dateBox.Checked = profile.ShowDate;
            astronomyBox.Checked = profile.ShowAstronomy;
            chimeBox.Checked = profile.Chime;
            RefreshLocations(profile);
            loading = false;
        }

        private void SelectFace(ClockFaceType faceType)
        {
            for (int i = 0; i < faceBox.Items.Count; i++)
            {
                FaceOption option = faceBox.Items[i] as FaceOption;
                if (option != null && option.Type == faceType)
                {
                    faceBox.SelectedIndex = i;
                    return;
                }
            }
            faceBox.SelectedIndex = 0;
        }

        private void RefreshLocations(ClockProfile profile)
        {
            locationList.Items.Clear();
            foreach (ClockLocation location in profile.Locations)
            {
                locationList.Items.Add(FormatLocation(location));
            }
            if (locationList.Items.Count > 0)
            {
                locationList.SelectedIndex = 0;
            }
        }

        private static string FormatLocation(ClockLocation location)
        {
            return location.City + "   (" + location.TimeZoneId + ")   " + location.CoordinatesText();
        }

        private ClockProfile CurrentProfile
        {
            get { return settings.Profiles[currentProfileIndex]; }
        }

        private void CommitEditor()
        {
            if (loading || currentProfileIndex < 0 || currentProfileIndex >= settings.Profiles.Count)
            {
                return;
            }
            ClockProfile profile = CurrentProfile;
            profile.Name = string.IsNullOrEmpty(nameBox.Text.Trim()) ? "Profile" : nameBox.Text.Trim();
            FaceOption face = faceBox.SelectedItem as FaceOption;
            profile.FaceType = face == null ? ClockFaceType.Analog : face.Type;
            profile.Use24Hour = hour24Box.Checked;
            profile.ShowSeconds = secondsBox.Checked;
            profile.ShowDate = dateBox.Checked;
            profile.ShowAstronomy = astronomyBox.Checked;
            profile.Chime = chimeBox.Checked;
            profile.Normalize();

            if (profileList.Items.Count > currentProfileIndex)
            {
                profileList.Items[currentProfileIndex] = profile.Name;
            }
        }

        private void AddProfile()
        {
            CommitEditor();
            ClockProfile profile = ClockProfile.CreateDefault("New profile");
            settings.Profiles.Add(profile);
            currentProfileIndex = settings.Profiles.Count - 1;
            settings.ActiveProfileIndex = currentProfileIndex;
            LoadProfiles();
        }

        private void RenameProfile()
        {
            string current = CurrentProfile.Name;
            using (TextInputForm input = new TextInputForm("Rename profile", "Name:", current))
            {
                if (input.ShowDialog() == DialogResult.OK)
                {
                    CurrentProfile.Name = input.Value;
                    CommitEditor();
                    LoadProfiles();
                }
            }
        }

        private void DuplicateProfile()
        {
            CommitEditor();
            ClockProfile copy = CurrentProfile.Clone();
            copy.Name = copy.Name + " copy";
            settings.Profiles.Add(copy);
            currentProfileIndex = settings.Profiles.Count - 1;
            settings.ActiveProfileIndex = currentProfileIndex;
            LoadProfiles();
        }

        private void DeleteProfile()
        {
            if (settings.Profiles.Count <= 1)
            {
                MessageBox.Show("At least one profile is required.", "World Clock",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Delete profile \"" + CurrentProfile.Name + "\"?", "World Clock",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            settings.Profiles.RemoveAt(currentProfileIndex);
            if (currentProfileIndex >= settings.Profiles.Count)
            {
                currentProfileIndex = settings.Profiles.Count - 1;
            }
            settings.ActiveProfileIndex = currentProfileIndex;
            LoadProfiles();
        }

        private void AddLocation()
        {
            ClockProfile profile = CurrentProfile;
            if (profile.Locations.Count >= 7)
            {
                MessageBox.Show("A profile can contain at most seven locations.", "World Clock",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ClockLocation location = new ClockLocation("Berlin", "W. Europe Standard Time", 52.5200, 13.4050);
            using (LocationEditForm form = new LocationEditForm(location))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    profile.Locations.Add(form.Location);
                    RefreshLocations(profile);
                    locationList.SelectedIndex = locationList.Items.Count - 1;
                }
            }
        }

        private void EditLocation()
        {
            int index = locationList.SelectedIndex;
            ClockProfile profile = CurrentProfile;
            if (index < 0 || index >= profile.Locations.Count)
            {
                return;
            }
            using (LocationEditForm form = new LocationEditForm(profile.Locations[index]))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    profile.Locations[index] = form.Location;
                    RefreshLocations(profile);
                    locationList.SelectedIndex = index;
                }
            }
        }

        private void RemoveLocation()
        {
            int index = locationList.SelectedIndex;
            ClockProfile profile = CurrentProfile;
            if (index < 0 || index >= profile.Locations.Count)
            {
                return;
            }
            if (profile.Locations.Count <= 1)
            {
                MessageBox.Show("A profile needs at least one location.", "World Clock",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            profile.Locations.RemoveAt(index);
            RefreshLocations(profile);
            if (locationList.Items.Count > 0)
            {
                locationList.SelectedIndex = Math.Min(index, locationList.Items.Count - 1);
            }
        }

        private void MoveLocation(int delta)
        {
            int index = locationList.SelectedIndex;
            ClockProfile profile = CurrentProfile;
            int target = index + delta;
            if (index < 0 || index >= profile.Locations.Count ||
                target < 0 || target >= profile.Locations.Count)
            {
                return;
            }
            ClockLocation location = profile.Locations[index];
            profile.Locations.RemoveAt(index);
            profile.Locations.Insert(target, location);
            RefreshLocations(profile);
            locationList.SelectedIndex = target;
        }

        private void CommitAndClose()
        {
            CommitEditor();
            settings.ActiveProfileIndex = currentProfileIndex;
            settings.Normalize();
            settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    internal sealed class FaceOption
    {
        internal string Label { get; private set; }
        internal ClockFaceType Type { get; private set; }

        internal FaceOption(string label, ClockFaceType type)
        {
            Label = label;
            Type = type;
        }

        public override string ToString()
        {
            return Label;
        }
    }

    internal sealed class LocationEditForm : Form
    {
        private readonly ComboBox presetBox;
        private readonly TextBox cityBox;
        private readonly ComboBox zoneBox;
        private readonly NumericUpDown latitudeBox;
        private readonly NumericUpDown longitudeBox;

        internal ClockLocation Location { get; private set; }

        internal LocationEditForm(ClockLocation location)
        {
            Location = location.Clone();
            Text = "Location";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(500, 300);

            Label presetLabel = new Label();
            presetLabel.Text = "City preset:";
            presetLabel.SetBounds(16, 18, 90, 22);
            Controls.Add(presetLabel);

            presetBox = new ComboBox();
            presetBox.DropDownStyle = ComboBoxStyle.DropDownList;
            presetBox.SetBounds(112, 15, 368, 24);
            foreach (CityEntry entry in CityCatalog.All)
            {
                presetBox.Items.Add(entry);
            }
            presetBox.SelectedIndexChanged += delegate { ApplyPreset(); };
            Controls.Add(presetBox);

            Label cityLabel = new Label();
            cityLabel.Text = "City:";
            cityLabel.SetBounds(16, 56, 90, 22);
            Controls.Add(cityLabel);

            cityBox = new TextBox();
            cityBox.SetBounds(112, 53, 368, 24);
            cityBox.Text = location.City;
            Controls.Add(cityBox);

            Label zoneLabel = new Label();
            zoneLabel.Text = "Time zone:";
            zoneLabel.SetBounds(16, 94, 90, 22);
            Controls.Add(zoneLabel);

            zoneBox = new ComboBox();
            zoneBox.DropDownStyle = ComboBoxStyle.DropDownList;
            zoneBox.SetBounds(112, 91, 368, 24);
            List<TimeZoneInfo> zones = new List<TimeZoneInfo>(TimeZoneInfo.GetSystemTimeZones());
            zones.Sort(delegate(TimeZoneInfo a, TimeZoneInfo b)
            {
                return string.Compare(a.DisplayName, b.DisplayName, StringComparison.CurrentCulture);
            });
            foreach (TimeZoneInfo zone in zones)
            {
                zoneBox.Items.Add(zone);
            }
            SelectZone(location.TimeZoneId);
            Controls.Add(zoneBox);

            Label latitudeLabel = new Label();
            latitudeLabel.Text = "Latitude:";
            latitudeLabel.SetBounds(16, 132, 90, 22);
            Controls.Add(latitudeLabel);

            latitudeBox = new NumericUpDown();
            latitudeBox.DecimalPlaces = 4;
            latitudeBox.Minimum = -90;
            latitudeBox.Maximum = 90;
            latitudeBox.Increment = 0.1m;
            latitudeBox.SetBounds(112, 129, 150, 24);
            latitudeBox.Value = Clamp((decimal)location.Latitude, -90, 90);
            Controls.Add(latitudeBox);

            Label longitudeLabel = new Label();
            longitudeLabel.Text = "Longitude:";
            longitudeLabel.SetBounds(278, 132, 80, 22);
            Controls.Add(longitudeLabel);

            longitudeBox = new NumericUpDown();
            longitudeBox.DecimalPlaces = 4;
            longitudeBox.Minimum = -180;
            longitudeBox.Maximum = 180;
            longitudeBox.Increment = 0.1m;
            longitudeBox.SetBounds(360, 129, 120, 24);
            longitudeBox.Value = Clamp((decimal)location.Longitude, -180, 180);
            Controls.Add(longitudeBox);

            Label hint = new Label();
            hint.Text = "Latitude and longitude are used for sunrise, sunset and moon phase.";
            hint.SetBounds(16, 170, 464, 40);
            hint.ForeColor = Color.DimGray;
            Controls.Add(hint);

            Button ok = new Button();
            ok.Text = "OK";
            ok.SetBounds(296, 252, 90, 28);
            ok.Click += delegate { Commit(); };
            Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.SetBounds(392, 252, 90, 28);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
        }

        private static decimal Clamp(decimal value, decimal minimum, decimal maximum)
        {
            if (value < minimum)
            {
                return minimum;
            }
            if (value > maximum)
            {
                return maximum;
            }
            return value;
        }

        private void SelectZone(string timeZoneId)
        {
            for (int i = 0; i < zoneBox.Items.Count; i++)
            {
                TimeZoneInfo zone = zoneBox.Items[i] as TimeZoneInfo;
                if (zone != null && zone.Id == timeZoneId)
                {
                    zoneBox.SelectedIndex = i;
                    return;
                }
            }
            if (zoneBox.Items.Count > 0)
            {
                zoneBox.SelectedIndex = 0;
            }
        }

        private void ApplyPreset()
        {
            CityEntry entry = presetBox.SelectedItem as CityEntry;
            if (entry == null)
            {
                return;
            }
            cityBox.Text = entry.City;
            SelectZone(entry.TimeZoneId);
            latitudeBox.Value = Clamp((decimal)entry.Latitude, -90, 90);
            longitudeBox.Value = Clamp((decimal)entry.Longitude, -180, 180);
        }

        private void Commit()
        {
            string city = cityBox.Text.Trim();
            if (city.Length == 0)
            {
                MessageBox.Show("Please enter a city name.", "World Clock",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            TimeZoneInfo zone = zoneBox.SelectedItem as TimeZoneInfo;
            if (zone == null)
            {
                MessageBox.Show("Please select a time zone.", "World Clock",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Location = new ClockLocation(city, zone.Id, (double)latitudeBox.Value, (double)longitudeBox.Value);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    internal sealed class TextInputForm : Form
    {
        private readonly TextBox input;

        internal string Value
        {
            get { return input.Text.Trim(); }
        }

        internal TextInputForm(string title, string label, string value)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(380, 130);

            Label caption = new Label();
            caption.Text = label;
            caption.SetBounds(16, 18, 348, 22);
            Controls.Add(caption);

            input = new TextBox();
            input.SetBounds(16, 44, 348, 24);
            input.Text = value;
            Controls.Add(input);

            Button ok = new Button();
            ok.Text = "OK";
            ok.SetBounds(176, 88, 90, 28);
            ok.Click += delegate
            {
                if (input.Text.Trim().Length == 0)
                {
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.SetBounds(272, 88, 90, 28);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
        }
    }

    internal sealed class CityEntry
    {
        internal string City { get; private set; }
        internal string TimeZoneId { get; private set; }
        internal double Latitude { get; private set; }
        internal double Longitude { get; private set; }

        internal CityEntry(string city, string timeZoneId, double latitude, double longitude)
        {
            City = city;
            TimeZoneId = timeZoneId;
            Latitude = latitude;
            Longitude = longitude;
        }

        public override string ToString()
        {
            return City;
        }
    }

    internal static class CityCatalog
    {
        internal static readonly CityEntry[] All =
        {
            new CityEntry("Berlin", "W. Europe Standard Time", 52.5200, 13.4050),
            new CityEntry("Hamburg", "W. Europe Standard Time", 53.5511, 9.9937),
            new CityEntry("Munich", "W. Europe Standard Time", 48.1351, 11.5820),
            new CityEntry("Frankfurt", "W. Europe Standard Time", 50.1109, 8.6821),
            new CityEntry("Cologne", "W. Europe Standard Time", 50.9375, 6.9603),
            new CityEntry("Vienna", "W. Europe Standard Time", 48.2082, 16.3738),
            new CityEntry("Zurich", "W. Europe Standard Time", 47.3769, 8.5417),
            new CityEntry("Amsterdam", "W. Europe Standard Time", 52.3676, 4.9041),
            new CityEntry("Brussels", "W. Europe Standard Time", 50.8503, 4.3517),
            new CityEntry("Rome", "W. Europe Standard Time", 41.9028, 12.4964),
            new CityEntry("Copenhagen", "W. Europe Standard Time", 55.6761, 12.5683),
            new CityEntry("Stockholm", "W. Europe Standard Time", 59.3293, 18.0686),
            new CityEntry("Oslo", "W. Europe Standard Time", 59.9139, 10.7522),
            new CityEntry("Paris", "Romance Standard Time", 48.8566, 2.3522),
            new CityEntry("Madrid", "Romance Standard Time", 40.4168, -3.7038),
            new CityEntry("Barcelona", "Romance Standard Time", 41.3851, 2.1734),
            new CityEntry("Lisbon", "GMT Standard Time", 38.7223, -9.1393),
            new CityEntry("London", "GMT Standard Time", 51.5074, -0.1278),
            new CityEntry("Dublin", "GMT Standard Time", 53.3498, -6.2603),
            new CityEntry("Warsaw", "Central European Standard Time", 52.2297, 21.0122),
            new CityEntry("Prague", "Central European Standard Time", 50.0755, 14.4378),
            new CityEntry("Budapest", "Central European Standard Time", 47.4979, 19.0402),
            new CityEntry("Athens", "GTB Standard Time", 37.9838, 23.7275),
            new CityEntry("Helsinki", "FLE Standard Time", 60.1699, 24.9384),
            new CityEntry("Kyiv", "FLE Standard Time", 50.4501, 30.5234),
            new CityEntry("Istanbul", "Turkey Standard Time", 41.0082, 28.9784),
            new CityEntry("Moscow", "Russian Standard Time", 55.7558, 37.6173),
            new CityEntry("Dubai", "Arabian Standard Time", 25.2048, 55.2708),
            new CityEntry("Riyadh", "Arab Standard Time", 24.7136, 46.6753),
            new CityEntry("Tehran", "Iran Standard Time", 35.6892, 51.3890),
            new CityEntry("New Delhi", "India Standard Time", 28.6139, 77.2090),
            new CityEntry("Mumbai", "India Standard Time", 19.0760, 72.8777),
            new CityEntry("Bangkok", "SE Asia Standard Time", 13.7563, 100.5018),
            new CityEntry("Singapore", "Singapore Standard Time", 1.3521, 103.8198),
            new CityEntry("Hong Kong", "China Standard Time", 22.3193, 114.1694),
            new CityEntry("Beijing", "China Standard Time", 39.9042, 116.4074),
            new CityEntry("Shanghai", "China Standard Time", 31.2304, 121.4737),
            new CityEntry("Seoul", "Korea Standard Time", 37.5665, 126.9780),
            new CityEntry("Tokyo", "Tokyo Standard Time", 35.6895, 139.6917),
            new CityEntry("Osaka", "Tokyo Standard Time", 34.6937, 135.5023),
            new CityEntry("Sydney", "AUS Eastern Standard Time", -33.8688, 151.2093),
            new CityEntry("Melbourne", "AUS Eastern Standard Time", -37.8136, 144.9631),
            new CityEntry("Auckland", "New Zealand Standard Time", -36.8485, 174.7633),
            new CityEntry("New York", "Eastern Standard Time", 40.7128, -74.0060),
            new CityEntry("Toronto", "Eastern Standard Time", 43.6532, -79.3832),
            new CityEntry("Chicago", "Central Standard Time", 41.8781, -87.6298),
            new CityEntry("Denver", "Mountain Standard Time", 39.7392, -104.9903),
            new CityEntry("Los Angeles", "Pacific Standard Time", 34.0522, -118.2437),
            new CityEntry("San Francisco", "Pacific Standard Time", 37.7749, -122.4194),
            new CityEntry("Seattle", "Pacific Standard Time", 47.6062, -122.3321),
            new CityEntry("Vancouver", "Pacific Standard Time", 49.2827, -123.1207),
            new CityEntry("Mexico City", "Central Standard Time (Mexico)", 19.4326, -99.1332),
            new CityEntry("Sao Paulo", "E. South America Standard Time", -23.5505, -46.6333),
            new CityEntry("Rio de Janeiro", "E. South America Standard Time", -22.9068, -43.1729),
            new CityEntry("Buenos Aires", "Argentina Standard Time", -34.6037, -58.3816),
            new CityEntry("Johannesburg", "South Africa Standard Time", -26.2041, 28.0473),
            new CityEntry("Cairo", "Egypt Standard Time", 30.0444, 31.2357),
            new CityEntry("Nairobi", "E. Africa Standard Time", -1.2921, 36.8219),
            new CityEntry("Casablanca", "Morocco Standard Time", 33.5731, -7.5898),
            new CityEntry("UTC", "UTC", 0.0000, 0.0000)
        };
    }
}
