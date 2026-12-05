using System;
using System.Text;
using MediaPortal.GUI.Library;

namespace WorldClock
{
    public class WorldClockWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 3357;

        [SkinControl(3)] protected GUITextScrollUpControl clocksText = null;
        [SkinControl(4)] protected GUILabelControl headerLabel = null;
        [SkinControl(5)] protected GUILabelControl footerLabel = null;

        private WorldClockSettings settings;
        private System.Windows.Forms.Timer timer;

        public WorldClockWindow()
        {
            GetID = WindowId;
        }

        public override int GetID
        {
            get { return WindowId; }
            set { }
        }

        public override bool Init()
        {
            return Load(GUIGraphicsContext.Skin + @"\WorldClock.xml");
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            settings = WorldClockSettings.Load();
            headerLabel.Label = "World Clock";
            UpdateClocks();

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += delegate { UpdateClocks(); };
            timer.Start();
        }

        protected override void OnPageDestroy(int newWindowId)
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
                timer = null;
            }
            base.OnPageDestroy(newWindowId);
        }

        private void UpdateClocks()
        {
            DateTime utc = DateTime.UtcNow;
            StringBuilder text = new StringBuilder();

            foreach (ClockLocation location in settings.Locations)
            {
                TimeZoneInfo zone;
                try
                {
                    zone = TimeZoneInfo.FindSystemTimeZoneById(location.TimeZoneId);
                }
                catch
                {
                    continue;
                }

                DateTime local = TimeZoneInfo.ConvertTimeFromUtc(utc, zone);
                string timeFormat = settings.Use24Hour
                    ? (settings.ShowSeconds ? "HH:mm:ss" : "HH:mm")
                    : (settings.ShowSeconds ? "hh:mm:ss tt" : "hh:mm tt");
                string line = location.City.PadRight(14) + "  " + local.ToString(timeFormat).PadLeft(11);
                if (settings.ShowDate)
                {
                    line += "   " + local.ToString("ddd dd.MM.") + "   " +
                            FormatOffset(zone.GetUtcOffset(utc));
                }
                text.AppendLine(line);
            }

            if (clocksText != null)
            {
                clocksText.Label = text.ToString();
            }
            if (footerLabel != null)
            {
                footerLabel.Label = settings.Locations.Count + " locations   |   INFO: seconds   |   MENU: settings";
            }
        }

        private static string FormatOffset(TimeSpan offset)
        {
            TimeSpan absolute = offset.Duration();
            return string.Format("UTC{0}{1:00}:{2:00}",
                offset < TimeSpan.Zero ? "-" : "+",
                absolute.Hours,
                absolute.Minutes);
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            base.OnAction(action);

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
            {
                settings.ShowSeconds = !settings.ShowSeconds;
                settings.Save();
                UpdateClocks();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_ACTIONMENU)
            {
                using (WorldClockSetupForm form = new WorldClockSetupForm(WorldClockSettings.Load()))
                {
                    if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        settings = WorldClockSettings.Load();
                        UpdateClocks();
                    }
                }
            }
        }

        #region ISetupForm

        public string PluginName()
        {
            return "World Clock";
        }

        public string Description()
        {
            return "Digital world clocks for configurable locations.";
        }

        public string Author()
        {
            return "Backdrop project";
        }

        public void ShowPlugin()
        {
            WorldClockSettings current = WorldClockSettings.Load();
            using (WorldClockSetupForm form = new WorldClockSetupForm(current))
            {
                form.ShowDialog();
            }
        }

        public bool CanEnable()
        {
            return true;
        }

        public int GetWindowId()
        {
            return WindowId;
        }

        public bool DefaultEnabled()
        {
            return true;
        }

        public bool HasSetup()
        {
            return true;
        }

        public bool GetHome(out string strButtonText, out string strButtonImage,
            out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText = PluginName();
            strButtonImage = string.Empty;
            strButtonImageFocus = string.Empty;
            strPictureImage = string.Empty;
            return true;
        }

        #endregion
    }
}
