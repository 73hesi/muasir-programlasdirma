using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace aptek
{
    /// <summary>
    /// MessageBox əvəzinə istifadə olunan kiçik, öz-özünə yox olan bildiriş.
    /// </summary>
    public static class Bildirim
    {
        private static readonly HashSet<System.Windows.Forms.Timer> Aktiv = new();

        public static void Goster(
            string metn,
            bool qaranliq = false,
            int interval = 3000)
        {
            var form = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                Size = new Size(300, 56),
                BackColor = qaranliq
                    ? Color.FromArgb(42, 47, 58)
                    : Color.FromArgb(30, 45, 70),
                ShowInTaskbar = false,
                TopMost = true
            };

            var label = new Label
            {
                Dock = DockStyle.Fill,
                Text = metn,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(8)
            };

            form.Controls.Add(label);

            var area = Screen.PrimaryScreen?.WorkingArea
                ?? Screen.AllScreens[0].WorkingArea;

            form.Location = new Point(
                area.Right - form.Width - 20,
                area.Bottom - form.Height - 20);

            var timer = new System.Windows.Forms.Timer
            {
                Interval = interval
            };

            timer.Tick += (_, _) =>
            {
                timer.Stop();
                Aktiv.Remove(timer);
                timer.Dispose();
                form.Close();
                form.Dispose();
            };

            Aktiv.Add(timer);
            timer.Start();
            form.Show();
        }
    }
}