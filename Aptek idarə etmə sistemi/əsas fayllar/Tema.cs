using System;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace aptek
{
    /// <summary>
    /// Bütün formalar üçün işıqlı/qaranlıq tema. Orijinal rənglər saxlanılır,
    /// işıqlı temaya qayıdanda dəqiq bərpa edilir.
    /// </summary>
    public static class Tema
    {
        private sealed class Orijinal
        {
            public Color Back, Fore, Grid, CellBack, CellFore, HeaderBack, HeaderFore;
        }

        private static readonly ConditionalWeakTable<Control, Orijinal> Kontroller = new();
        private static readonly ConditionalWeakTable<ToolStripItem, Orijinal> Menyular = new();

        public static bool Qaranliq { get; private set; }

        public static readonly Color TundiFon = Color.FromArgb(30, 34, 42);
        public static readonly Color TundiPanel = Color.FromArgb(42, 47, 58);
        public static readonly Color TundiYazi = Color.FromArgb(235, 240, 248);
        public static readonly Color TundiGrid = Color.FromArgb(60, 66, 78);

        /// <summary>Temanı dəyişib açıq olan bütün formalara tətbiq edir.</summary>
        public static void Degistir()
        {
            Qaranliq = !Qaranliq;
            foreach (Form f in Application.OpenForms.Cast<Form>().ToArray())
                Uygula(f);
        }

        /// <summary>Bir formu (və bütün alt kontrolarını) cari temaya uyğunlaşdırır.</summary>
        public static void Uygula(Control kok)
        {
            BiriniUygula(kok);

            foreach (Control alt in kok.Controls)
                Uygula(alt);

            if (kok is MenuStrip || kok is ToolStrip)
            {
                var strip = (ToolStrip)kok;
                BiriniUygula(strip);
                foreach (ToolStripItem item in strip.Items)
                    MenyuElemaniniUygula(item);
            }
        }

        private static void BiriniUygula(Control c)
        {
            if (!Kontroller.TryGetValue(c, out var o))
            {
                o = new Orijinal
                {
                    Back = c.BackColor,
                    Fore = c.ForeColor,
                    Grid = c is DataGridView g ? g.GridColor : Color.Empty,
                    CellBack = c is DataGridView g1 ? g1.DefaultCellStyle.BackColor : Color.Empty,
                    CellFore = c is DataGridView g2 ? g2.DefaultCellStyle.ForeColor : Color.Empty,
                    HeaderBack = c is DataGridView g3 ? g3.ColumnHeadersDefaultCellStyle.BackColor : Color.Empty,
                    HeaderFore = c is DataGridView g4 ? g4.ColumnHeadersDefaultCellStyle.ForeColor : Color.Empty
                };
                Kontroller.Add(c, o);
            }

            if (!Qaranliq)
            {
                c.BackColor = o.Back;
                c.ForeColor = o.Fore;
                if (c is DataGridView dg)
                {
                    dg.BackgroundColor = o.Back;
                    dg.GridColor = o.Grid;
                    dg.DefaultCellStyle.BackColor = o.CellBack;
                    dg.DefaultCellStyle.ForeColor = o.CellFore;
                    dg.ColumnHeadersDefaultCellStyle.BackColor = o.HeaderBack;
                    dg.ColumnHeadersDefaultCellStyle.ForeColor = o.HeaderFore;
                }
                return;
            }

            c.ForeColor = TundiYazi;

            if (c is Button)
            {
                // Düymələrin oranj/narış rəngi aksent olaraq qalır, yalnız yazı açılır
                c.ForeColor = Color.White;
                return;
            }

            if (c is DataGridView d)
            {
                d.BackgroundColor = TundiPanel;
                d.GridColor = TundiGrid;
                d.DefaultCellStyle.BackColor = TundiPanel;
                d.DefaultCellStyle.ForeColor = TundiYazi;
                d.ColumnHeadersDefaultCellStyle.BackColor = TundiFon;
                d.ColumnHeadersDefaultCellStyle.ForeColor = TundiYazi;
                return;
            }

            if (c is TextBox || c is ComboBox || c is NumericUpDown)
            {
                c.BackColor = TundiPanel;
                return;
            }

            if (c is Panel || c is GroupBox || c is Form || c is MenuStrip || c is ToolStrip ||
                c is Label || c is TableLayoutPanel || c is FlowLayoutPanel || c is SplitContainer)
            {
                c.BackColor = TundiFon;
                if (c is Panel || c is GroupBox) c.BackColor = TundiPanel;
            }
        }

        private static void MenyuElemaniniUygula(ToolStripItem item)
        {
            if (!Menyular.TryGetValue(item, out var o))
            {
                o = new Orijinal { Back = item.BackColor, Fore = item.ForeColor };
                Menyular.Add(item, o);
            }

            if (Qaranliq)
            {
                item.BackColor = TundiPanel;
                item.ForeColor = TundiYazi;
            }
            else
            {
                item.BackColor = o.Back;
                item.ForeColor = o.Fore;
            }

            if (item is ToolStripDropDownItem drop)
                foreach (ToolStripItem sub in drop.DropDownItems)
                    MenyuElemaniniUygula(sub);
        }
    }
}
