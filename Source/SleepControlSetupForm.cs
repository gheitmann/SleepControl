using System;
using System.Drawing;
using System.Windows.Forms;

namespace SleepControl
{
    internal sealed class SleepControlSetupForm : Form
    {
        private readonly SleepControlSettings settings;
        private readonly RadioButton sleepButton;
        private readonly RadioButton hibernateButton;
        private readonly RadioButton shutdownButton;
        private readonly RadioButton restartButton;

        internal SleepControlSetupForm(SleepControlSettings settings)
        {
            this.settings = settings;
            Text = "Sleep Control Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 220);

            Label label = new Label();
            label.Text = "Action when the timer expires:";
            label.SetBounds(16, 14, 320, 22);
            Controls.Add(label);

            sleepButton = new RadioButton();
            sleepButton.Text = "Sleep";
            sleepButton.SetBounds(28, 44, 280, 24);
            sleepButton.Checked = settings.Action == "Sleep";
            Controls.Add(sleepButton);

            hibernateButton = new RadioButton();
            hibernateButton.Text = "Hibernate";
            hibernateButton.SetBounds(28, 72, 280, 24);
            hibernateButton.Checked = settings.Action == "Hibernate";
            Controls.Add(hibernateButton);

            shutdownButton = new RadioButton();
            shutdownButton.Text = "Shutdown";
            shutdownButton.SetBounds(28, 100, 280, 24);
            shutdownButton.Checked = settings.Action == "Shutdown";
            Controls.Add(shutdownButton);

            restartButton = new RadioButton();
            restartButton.Text = "Restart";
            restartButton.SetBounds(28, 128, 280, 24);
            restartButton.Checked = settings.Action == "Restart";
            Controls.Add(restartButton);

            Button ok = new Button();
            ok.Text = "OK";
            ok.SetBounds(160, 170, 90, 28);
            ok.Click += delegate
            {
                if (hibernateButton.Checked) settings.Action = "Hibernate";
                else if (shutdownButton.Checked) settings.Action = "Shutdown";
                else if (restartButton.Checked) settings.Action = "Restart";
                else settings.Action = "Sleep";
                settings.Save();
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.SetBounds(260, 170, 90, 28);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
        }
    }
}
