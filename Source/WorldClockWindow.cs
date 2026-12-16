using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;

namespace WorldClock
{
    [PluginIcons("WorldClock.PluginIcon.png", "WorldClock.PluginIconDisabled.png")]
    public class WorldClockWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 7978;

        [SkinControl(4)] protected GUILabelControl headerLabel = null;
        [SkinControl(5)] protected GUILabelControl footerLabel = null;
        [SkinControl(6)] protected GUILabelControl profileLabel = null;

        private WorldClockSettings settings;
        private ClockProfile profile;
        private System.Windows.Forms.Timer timer;
        private Color accent = Color.FromArgb(255, 0, 200, 255);
        private int lastSecond = -1;
        private string lastChimeKey = string.Empty;
        private bool german;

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
            profile = settings.ActiveProfile;
            german = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("de", StringComparison.OrdinalIgnoreCase);
            accent = ResolveAccent();
            ApplyProfile();

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 500;
            timer.Tick += delegate { UpdateAll(false); };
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
            ChimePlayer.Stop();
            base.OnPageDestroy(newWindowId);
        }

        private void ApplyProfile()
        {
            profile = settings.ActiveProfile;
            SetLabel(headerLabel, "World Clock" + (string.IsNullOrEmpty(profile.Name) ? string.Empty : "   \u00B7   " + profile.Name));
            SetLabel(profileLabel, profile.Name);
            SetLabel(footerLabel, german
                ? "\u2190/\u2192 Profil   INFO: Ziffernblatt   OK: Sekunden   MENU: Einstellungen"
                : "\u2190/\u2192 profile   INFO: face   OK: seconds   MENU: settings");
            lastSecond = -1;
            UpdateAll(true);
        }

        private void UpdateAll(bool force)
        {
            if (profile == null)
            {
                return;
            }

            DateTime utc = DateTime.UtcNow;
            DateTime now = DateTime.Now;
            if (!force && now.Second == lastSecond)
            {
                CheckChime(now);
                return;
            }
            lastSecond = now.Second;

            UpdateProperties(utc);
            RenderClocks(utc);
            CheckChime(now);
        }

        private void CheckChime(DateTime now)
        {
            if (!profile.Chime || now.Minute != 0 || now.Second > 1)
            {
                return;
            }

            string key = now.ToString("yyyyMMddHH", CultureInfo.InvariantCulture);
            if (key == lastChimeKey)
            {
                return;
            }
            lastChimeKey = key;
            ChimePlayer.PlayHourly(now.Hour);
        }

        private void UpdateProperties(DateTime utc)
        {
            CultureInfo culture = CultureInfo.CurrentCulture;
            ClockLocation mainLocation = GetMainLocation();
            TimeZoneInfo mainZone = mainLocation.ResolveTimeZone();
            DateTime mainTime = TimeZoneInfo.ConvertTimeFromUtc(utc, mainZone);

            SetProperty("#WorldClock.MainClockTime", ClockRenderer.FormatTime(mainTime, profile.Use24Hour, profile.ShowSeconds));
            SetProperty("#WorldClock.MainClockDate", mainTime.ToString("dddd, dd.MM.yyyy", culture));
            SetProperty("#WorldClock.MainClockWeekNumber", GetWeekNumber(mainTime).ToString(CultureInfo.InvariantCulture));
            SetProperty("#WorldClock.MainClockLocation", mainLocation.City);
            SetProperty("#WorldClock.MainClockCoordinatesDegree", mainLocation.CoordinatesText());
            SetProperty("#WorldClock.MainClockTimeZone", mainZone.DisplayName);
            SetProperty("#WorldClock.MainClockFaceType", profile.FaceType.ToString());
            SetProperty("#WorldClock.MainClockTime24", mainTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture));
            SetProperty("#WorldClock.MainClockTime12", mainTime.ToString("h:mm:ss tt", CultureInfo.InvariantCulture));

            SetProperty("#WorldClock.TranslationWeek", german ? "KW" : "Week");
            SetProperty("#WorldClock.TranslationSunrise", german ? "Sonnenaufgang" : "Sunrise");
            SetProperty("#WorldClock.TranslationSunset", german ? "Sonnenuntergang" : "Sunset");
            SetProperty("#WorldClock.TranslationMoonPhase", german ? "Mondphase" : "Moon");

            SetProperty("#WorldClock.ProfileName", profile.Name);
            SetProperty("#WorldClock.ProfileIndex", (settings.ActiveProfileIndex + 1).ToString(CultureInfo.InvariantCulture));
            SetProperty("#WorldClock.ProfileCount", settings.Profiles.Count.ToString(CultureInfo.InvariantCulture));

            string sunrise = string.Empty;
            string sunset = string.Empty;
            string moonPhase = string.Empty;
            string moonAge = string.Empty;
            string moonIllumination = string.Empty;
            string daylightStart = string.Empty;
            string daylightEnd = string.Empty;

            if (profile.ShowAstronomy)
            {
                DateTime sunriseUtc;
                DateTime sunsetUtc;
                if (Astronomy.TryGetSunTimes(mainTime.Date, mainLocation.Latitude, mainLocation.Longitude,
                    out sunriseUtc, out sunsetUtc))
                {
                    DateTime sunriseLocal = TimeZoneInfo.ConvertTimeFromUtc(sunriseUtc, mainZone);
                    DateTime sunsetLocal = TimeZoneInfo.ConvertTimeFromUtc(sunsetUtc, mainZone);
                    sunrise = sunriseLocal.ToString("HH:mm", CultureInfo.InvariantCulture);
                    sunset = sunsetLocal.ToString("HH:mm", CultureInfo.InvariantCulture);
                }

                MoonInfo moon = Astronomy.GetMoonInfo(utc);
                moonPhase = Astronomy.GetMoonPhaseName(moon, german);
                moonAge = moon.AgeDays.ToString("0.0", CultureInfo.InvariantCulture) + (german ? " Tage" : " days");
                moonIllumination = (moon.Illumination * 100.0).ToString("0", CultureInfo.InvariantCulture) + " %";

                DateTime daylightFrom;
                DateTime daylightTo;
                if (Astronomy.TryGetDaylightTransitions(mainZone, mainTime.Year, out daylightFrom, out daylightTo))
                {
                    daylightStart = daylightFrom.ToString("dd.MM.yyyy HH:mm", culture);
                    daylightEnd = daylightTo.ToString("dd.MM.yyyy HH:mm", culture);
                }
            }

            SetProperty("#WorldClock.MainClockSunriseTime", sunrise);
            SetProperty("#WorldClock.MainClockSunsetTime", sunset);
            SetProperty("#WorldClock.MainClockMoonPhase", moonPhase);
            SetProperty("#WorldClock.MainClockMoonAge", moonAge);
            SetProperty("#WorldClock.MainClockMoonIllumination", moonIllumination);
            SetProperty("#WorldClock.MainClockDaylightStartDateTime", daylightStart);
            SetProperty("#WorldClock.MainClockDaylightEndDateTime", daylightEnd);

            for (int index = 1; index <= 6; index++)
            {
                string prefix = "#WorldClock.AdditionalClock" + index.ToString(CultureInfo.InvariantCulture);
                if (index < profile.Locations.Count)
                {
                    ClockLocation location = profile.Locations[index];
                    TimeZoneInfo zone = location.ResolveTimeZone();
                    DateTime local = TimeZoneInfo.ConvertTimeFromUtc(utc, zone);
                    SetProperty(prefix + "Enabled", "true");
                    SetProperty(prefix + "Date", local.ToString("dddd, dd.MM.yyyy HH:mm", culture));
                    SetProperty(prefix + "Location", location.City);
                    SetProperty(prefix + "TimezoneDescription", zone.DisplayName);
                }
                else
                {
                    SetProperty(prefix + "Enabled", "false");
                    SetProperty(prefix + "Date", string.Empty);
                    SetProperty(prefix + "Location", string.Empty);
                    SetProperty(prefix + "TimezoneDescription", string.Empty);
                }
            }
        }

        private ClockLocation GetMainLocation()
        {
            if (profile.Locations.Count > 0)
            {
                return profile.Locations[0];
            }
            TimeZoneInfo zone = TimeZoneInfo.Local;
            return new ClockLocation(zone.StandardName, zone.Id, 0, 0);
        }

        private static int GetWeekNumber(DateTime time)
        {
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time,
                CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        private void RenderClocks(DateTime utc)
        {
            for (int index = 0; index <= 6; index++)
            {
                ClockLocation location;
                if (index < profile.Locations.Count)
                {
                    location = profile.Locations[index];
                }
                else if (index == 0)
                {
                    location = GetMainLocation();
                }
                else
                {
                    HideClock(index);
                    continue;
                }

                TimeZoneInfo zone = location.ResolveTimeZone();
                DateTime local = TimeZoneInfo.ConvertTimeFromUtc(utc, zone);
                ClockRenderContext context = new ClockRenderContext();
                context.Time = local;
                context.UtcNow = utc;
                context.City = location.City;
                context.TimeZoneDescription = zone.DisplayName;
                context.FaceType = profile.FaceType;
                context.Use24Hour = profile.Use24Hour;
                context.ShowSeconds = profile.ShowSeconds;
                context.ShowDate = profile.ShowDate;
                context.DateText = local.ToString("dddd, dd.MM.yyyy", CultureInfo.CurrentCulture);
                context.Accent = accent;
                context.Culture = CultureInfo.CurrentCulture;
                context.German = german;
                context.IsMain = index == 0;

                GUIImage target = ResolveTarget(index, profile.FaceType);
                if (target == null)
                {
                    continue;
                }

                SetClockVisibility(index, target);
                RenderToControl(target, context);
            }
        }

        private GUIImage ResolveTarget(int clockIndex, ClockFaceType faceType)
        {
            int typedId = 100 + ((int)faceType) * 10 + clockIndex;
            GUIImage typed = FindImage(typedId);
            if (typed != null)
            {
                return typed;
            }
            return FindImage(100 + clockIndex);
        }

        private GUIImage FindImage(int controlId)
        {
            try
            {
                GUIControl control = GetControl(controlId);
                return control as GUIImage;
            }
            catch
            {
                return null;
            }
        }

        private void SetClockVisibility(int clockIndex, GUIImage target)
        {
            for (int type = 0; type <= 6; type++)
            {
                GUIImage candidate = FindImage(100 + type * 10 + clockIndex);
                if (candidate == null)
                {
                    continue;
                }
                try
                {
                    candidate.Visible = candidate == target;
                }
                catch
                {
                }
            }
        }

        private void HideClock(int clockIndex)
        {
            for (int type = 0; type <= 6; type++)
            {
                GUIImage candidate = FindImage(100 + type * 10 + clockIndex);
                if (candidate == null)
                {
                    continue;
                }
                try
                {
                    candidate.Visible = false;
                }
                catch
                {
                }
            }
        }

        private void RenderToControl(GUIImage control, ClockRenderContext context)
        {
            int width = control.RenderWidth > 0 ? control.RenderWidth : control.Width;
            int height = control.RenderHeight > 0 ? control.RenderHeight : control.Height;
            if (width < 24 || height < 24)
            {
                return;
            }

            string tag = string.Format(CultureInfo.InvariantCulture, "[WorldClock_{0}_{1}x{2}]",
                control.GetID, width, height);

            if (control.FileName != tag)
            {
                try
                {
                    control.Dispose();
                }
                catch
                {
                }
                try
                {
                    control.RemoveMemoryImageTexture();
                }
                catch
                {
                }
                control.FileName = tag;
                control.SetMemoryImageSize(width, height);
                control.AllocResources();
            }

            Bitmap bitmap;
            if (!control.LockMemoryImageTexture(out bitmap))
            {
                control.SetMemoryImageSize(width, height);
                control.AllocResources();
                if (!control.LockMemoryImageTexture(out bitmap))
                {
                    return;
                }
            }

            try
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    ClockRenderer.Render(graphics, width, height, context);
                }
            }
            catch (Exception ex)
            {
                Log.Error("WorldClock: render failed " + tag + " : " + ex);
            }
            finally
            {
                control.UnLockMemoryImageTexture();
            }
            control.Refresh();
        }

        private void SetProperty(string name, string value)
        {
            GUIPropertyManager.SetProperty(name, value ?? string.Empty);
        }

        private static void SetLabel(GUILabelControl label, string text)
        {
            if (label != null)
            {
                label.Label = text;
            }
        }

        private Color ResolveAccent()
        {
            string name = (GUIGraphicsContext.SkinName ?? string.Empty).ToLowerInvariant();
            if (name.Contains("backdrop"))
            {
                return Color.FromArgb(255, 224, 150, 60);
            }
            if (name.Contains("titan"))
            {
                return Color.FromArgb(255, 0, 160, 255);
            }
            if (name.Contains("apollo"))
            {
                return Color.FromArgb(255, 0, 220, 200);
            }
            if (name.Contains("purevision"))
            {
                return Color.FromArgb(255, 80, 180, 255);
            }
            if (name.Contains("defaultwide"))
            {
                return Color.FromArgb(255, 0, 150, 255);
            }
            if (name.Contains("maya"))
            {
                return Color.FromArgb(255, 255, 180, 60);
            }
            return Color.FromArgb(255, 0, 200, 255);
        }

        private void CycleFace()
        {
            int next = ((int)profile.FaceType + 1) % 7;
            profile.FaceType = (ClockFaceType)next;
            settings.Save();
            ApplyProfile();
        }

        private void ToggleSeconds()
        {
            profile.ShowSeconds = !profile.ShowSeconds;
            settings.Save();
            ApplyProfile();
        }

        private void ChangeProfile(int delta)
        {
            if (settings.Profiles.Count < 2)
            {
                return;
            }
            int index = settings.ActiveProfileIndex + delta;
            if (index < 0)
            {
                index = settings.Profiles.Count - 1;
            }
            else if (index >= settings.Profiles.Count)
            {
                index = 0;
            }
            settings.ActiveProfileIndex = index;
            settings.Save();
            ApplyProfile();
        }

        private void OpenSettings()
        {
            using (WorldClockSetupForm form = new WorldClockSetupForm(settings))
            {
                if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    settings = WorldClockSettings.Load();
                    ApplyProfile();
                }
            }
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_ACTIONMENU)
            {
                OpenSettings();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
            {
                CycleFace();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SELECT_ITEM)
            {
                ToggleSeconds();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_LEFT ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_UP ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PAGE_UP)
            {
                ChangeProfile(-1);
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_RIGHT ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_DOWN ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PAGE_DOWN)
            {
                ChangeProfile(1);
                return;
            }

            base.OnAction(action);
        }

        #region ISetupForm

        public string PluginName()
        {
            return "World Clock";
        }

        public string Description()
        {
            return "World clocks with analog, digital, text, binary, dice, Enigma and Tron faces, astronomy, profiles and chime.";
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
