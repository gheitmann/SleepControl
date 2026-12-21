using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace SleepControl
{
    internal static class SleepTimer
    {
        private static System.Threading.Timer timer;
        private static DateTime startTime;
        private static DateTime endTime;
        private static string pendingAction;
        private static bool active;

        internal static bool IsActive
        {
            get { return active; }
        }

        internal static DateTime StartTimeLocal
        {
            get { return startTime.ToLocalTime(); }
        }

        internal static DateTime EndTimeLocal
        {
            get { return endTime.ToLocalTime(); }
        }

        internal static int RemainingSeconds
        {
            get
            {
                if (!active)
                {
                    return 0;
                }
                int seconds = (int)Math.Ceiling((endTime - DateTime.UtcNow).TotalSeconds);
                return seconds < 0 ? 0 : seconds;
            }
        }

        internal static void Start(int minutes, string action)
        {
            Cancel();
            pendingAction = action;
            startTime = DateTime.UtcNow;
            endTime = DateTime.UtcNow.AddMinutes(minutes);
            active = true;
            timer = new System.Threading.Timer(Tick, null, 1000, 1000);
        }

        internal static void Cancel()
        {
            active = false;
            if (timer != null)
            {
                timer.Dispose();
                timer = null;
            }
        }

        private static void Tick(object state)
        {
            if (!active)
            {
                return;
            }
            if (DateTime.UtcNow < endTime)
            {
                return;
            }

            string action = pendingAction;
            Cancel();
            Execute(action);
        }

        private static void Execute(string action)
        {
            try
            {
                switch (action)
                {
                    case "Hibernate":
                        Application.SetSuspendState(PowerState.Hibernate, false, false);
                        break;
                    case "Shutdown":
                        Process.Start("shutdown", "/s /t 0");
                        break;
                    case "Restart":
                        Process.Start("shutdown", "/r /t 0");
                        break;
                    default:
                        Application.SetSuspendState(PowerState.Suspend, false, false);
                        break;
                }
            }
            catch
            {
                // The action is best effort; nothing else to do here.
            }
        }
    }

    internal sealed class SleepControlSettings
    {
        private const string Section = "SleepControl";

        internal string Action { get; set; }

        internal SleepControlSettings()
        {
            Action = "Sleep";
        }

        internal static SleepControlSettings Load()
        {
            SleepControlSettings settings = new SleepControlSettings();
            try
            {
                using (MediaPortal.Profile.Settings reader = new MediaPortal.Profile.MPSettings())
                {
                    settings.Action = reader.GetValueAsString(Section, "action", settings.Action);
                }
            }
            catch
            {
            }
            if (settings.Action != "Sleep" && settings.Action != "Hibernate" &&
                settings.Action != "Shutdown" && settings.Action != "Restart")
            {
                settings.Action = "Sleep";
            }
            return settings;
        }

        internal void Save()
        {
            using (MediaPortal.Profile.Settings writer = new MediaPortal.Profile.MPSettings())
            {
                writer.SetValue(Section, "action", Action);
            }
        }
    }
}
