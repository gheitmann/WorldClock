using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WorldClock
{
    internal sealed class WorldClockSetupForm : Form
    {
        private readonly WorldClockSettings settings;
        private readonly CheckedListBox cityList;
        private readonly CheckBox formatBox;
        private readonly CheckBox secondsBox;
        private readonly CheckBox dateBox;

        internal WorldClockSetupForm(WorldClockSettings settings)
        {
            this.settings = settings;
            Text = "World Clock Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(480, 470);

            Label citiesLabel = new Label();
            citiesLabel.Text = "Clock locations (up to 10):";
            citiesLabel.SetBounds(16, 12, 440, 22);
            Controls.Add(citiesLabel);

            cityList = new CheckedListBox();
            cityList.CheckOnClick = true;
            cityList.SetBounds(16, 38, 440, 300);
            foreach (LocationOption option in LocationOption.All)
            {
                bool selected = false;
                foreach (ClockLocation location in settings.Locations)
                {
                    if (location.TimeZoneId == option.TimeZoneId)
                    {
                        selected = true;
                        break;
                    }
                }
                cityList.Items.Add(option, selected);
            }
            Controls.Add(cityList);

            formatBox = new CheckBox();
            formatBox.Text = "24-hour format";
            formatBox.Checked = settings.Use24Hour;
            formatBox.SetBounds(16, 352, 200, 24);
            Controls.Add(formatBox);

            secondsBox = new CheckBox();
            secondsBox.Text = "Show seconds";
            secondsBox.Checked = settings.ShowSeconds;
            secondsBox.SetBounds(230, 352, 200, 24);
            Controls.Add(secondsBox);

            dateBox = new CheckBox();
            dateBox.Text = "Show date and UTC offset";
            dateBox.Checked = settings.ShowDate;
            dateBox.SetBounds(16, 382, 300, 24);
            Controls.Add(dateBox);

            Button ok = new Button();
            ok.Text = "OK";
            ok.SetBounds(270, 420, 90, 28);
            ok.Click += delegate
            {
                List<ClockLocation> selected = new List<ClockLocation>();
                foreach (object item in cityList.CheckedItems)
                {
                    LocationOption option = item as LocationOption;
                    if (option != null && selected.Count < 10)
                    {
                        selected.Add(new ClockLocation(option.City, option.TimeZoneId));
                    }
                }
                if (selected.Count == 0)
                {
                    selected.Add(new ClockLocation("Berlin", "W. Europe Standard Time"));
                }

                settings.Locations = selected;
                settings.Use24Hour = formatBox.Checked;
                settings.ShowSeconds = secondsBox.Checked;
                settings.ShowDate = dateBox.Checked;
                settings.Save();
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.SetBounds(370, 420, 90, 28);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
        }
    }

    internal sealed class LocationOption
    {
        internal static readonly LocationOption[] All =
        {
            new LocationOption("Berlin", "W. Europe Standard Time"),
            new LocationOption("London", "GMT Standard Time"),
            new LocationOption("Moscow", "Russian Standard Time"),
            new LocationOption("Dubai", "Arabian Standard Time"),
            new LocationOption("New Delhi", "India Standard Time"),
            new LocationOption("Singapore", "Singapore Standard Time"),
            new LocationOption("Tokyo", "Tokyo Standard Time"),
            new LocationOption("Sydney", "AUS Eastern Standard Time"),
            new LocationOption("New York", "Eastern Standard Time"),
            new LocationOption("Chicago", "Central Standard Time"),
            new LocationOption("Denver", "Mountain Standard Time"),
            new LocationOption("Los Angeles", "Pacific Standard Time"),
            new LocationOption("Sao Paulo", "E. South America Standard Time")
        };

        internal string City { get; private set; }
        internal string TimeZoneId { get; private set; }

        private LocationOption(string city, string timeZoneId)
        {
            City = city;
            TimeZoneId = timeZoneId;
        }

        public override string ToString()
        {
            return City;
        }
    }
}
