using System;
using System.Collections.Generic;
using MediaPortal.GUI.Library;

namespace SleepControl
{
    public class SleepControlWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 3360;
        private static readonly int[] Presets = { 15, 30, 45, 60, 90, 120 };

        [SkinControl(3)] protected GUIListControl presetList = null;
        [SkinControl(4)] protected GUILabelControl headerLabel = null;
        [SkinControl(5)] protected GUILabelControl statusLabel = null;

        private SleepControlSettings settings;
        private System.Windows.Forms.Timer uiTimer;

        public SleepControlWindow()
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
            SleepControlSettings loaded = SleepControlSettings.Load();
            settings = loaded;
            PublishProperties(loaded);
            return Load(GUIGraphicsContext.Skin + @"\SleepControl.xml");
        }

        private static string CounterText(int seconds)
        {
            return (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        }

        private static void PublishProperties(SleepControlSettings config)
        {
            bool active = SleepTimer.IsActive;
            string action = config == null ? "Sleep" : config.Action;
            string counter = active ? CounterText(SleepTimer.RemainingSeconds) : "";
            string start = active ? SleepTimer.StartTimeLocal.ToString("HH:mm") : "";
            string end = active ? SleepTimer.EndTimeLocal.ToString("HH:mm") : "";
            string status = active ? "Timer active" : "No timer";

            GUIPropertyManager.SetProperty("#SleepControl.Active", active ? "true" : "false");
            GUIPropertyManager.SetProperty("#SleepControl.Remaining", SleepTimer.RemainingSeconds.ToString());
            GUIPropertyManager.SetProperty("#SleepControl.Action", action);
            // Legacy/alternative property names used by existing skins.
            GUIPropertyManager.SetProperty("#SleepControl.Method", action);
            GUIPropertyManager.SetProperty("#SleepControl.Counter", counter);
            GUIPropertyManager.SetProperty("#SleepControl.Start", start);
            GUIPropertyManager.SetProperty("#SleepControl.End", end);
            GUIPropertyManager.SetProperty("#SleepControl.Text", active ? counter : "");
            GUIPropertyManager.SetProperty("#SleepControl.Image", "");
            GUIPropertyManager.SetProperty("#SleepControl.Activity", active ? "Active" : "Inactive");
            GUIPropertyManager.SetProperty("#SleepControl.Status", status);
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            settings = SleepControlSettings.Load();
            FillList();
            headerLabel.Label = "Sleep Control";

            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 1000;
            uiTimer.Tick += delegate { UpdateStatus(); };
            uiTimer.Start();
            UpdateStatus();
        }

        protected override void OnPageDestroy(int newWindowId)
        {
            if (uiTimer != null)
            {
                uiTimer.Stop();
                uiTimer.Dispose();
                uiTimer = null;
            }
            base.OnPageDestroy(newWindowId);
        }

        private void FillList()
        {
            presetList.Clear();
            for (int i = 0; i < Presets.Length; i++)
            {
                GUIListItem item = new GUIListItem(Presets[i] + " minutes");
                item.ItemId = i;
                presetList.Add(item);
            }
            presetList.SelectedListItemIndex = 0;
        }

        private void UpdateStatus()
        {
            PublishProperties(settings);
            if (SleepTimer.IsActive)
            {
                int remaining = SleepTimer.RemainingSeconds;
                statusLabel.Label = "Timer active: " + (remaining / 60) + ":" +
                                    (remaining % 60).ToString("00") +
                                    "   |   action: " + settings.Action +
                                    "   |   REC: cancel   BACK: leave";
            }
            else
            {
                statusLabel.Label = "No timer. Select a duration and press OK." +
                                    "   |   action: " + settings.Action;
            }
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            base.OnAction(action);

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SELECT_ITEM)
            {
                GUIListItem item = presetList.SelectedListItem;
                if (item != null && item.ItemId >= 0 && item.ItemId < Presets.Length)
                {
                    SleepTimer.Start(Presets[item.ItemId], settings.Action);
                    Log.Info("SleepControl: timer started ({0} minutes, action {1})", Presets[item.ItemId], settings.Action);
                    UpdateStatus();
                }
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_RECORD)
            {
                SleepTimer.Cancel();
                Log.Info("SleepControl: timer cancelled");
                UpdateStatus();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_ACTIONMENU)
            {
                using (SleepControlSetupForm form = new SleepControlSetupForm(SleepControlSettings.Load()))
                {
                    if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        settings = SleepControlSettings.Load();
                        UpdateStatus();
                    }
                }
            }
        }

        #region ISetupForm

        public string PluginName()
        {
            return "Sleep Control";
        }

        public string Description()
        {
            return "Sleep timer with sleep, hibernate, shutdown and restart.";
        }

        public string Author()
        {
            return "Backdrop project";
        }

        public void ShowPlugin()
        {
            using (SleepControlSetupForm form = new SleepControlSetupForm(SleepControlSettings.Load()))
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
