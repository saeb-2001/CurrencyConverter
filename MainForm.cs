using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class MainForm : Form
    {
        private ICurrencyService service = new CurrencyService();
        private DataGridView grid = new DataGridView();
        private ComboBox cmbDate = new ComboBox();
        private ComboBox cmbFrom = new ComboBox();
        private ComboBox cmbTo = new ComboBox();
        private ComboBox cmbChart = new ComboBox();
        private TextBox txtAmount = new TextBox();
        private Label lblResult = new Label();
        private Label lblStats = new Label();
        private ListBox lstFavorites = new ListBox();
        private Panel pnlChart = new Panel();
        private Button btnToggle = new Button();

        public MainForm()
        {
            Text = "محول العملات";
            Width = 1000;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            LoadData();
            BuildControls();
            FillGrid();
        }

        private void LoadData()
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(folder)) folder = AppDomain.CurrentDomain.BaseDirectory;
            foreach (string file in Directory.GetFiles(folder, "*.json"))
                service.LoadFile(file);
        }

        private void BuildControls()
        {
            grid.Left = 20; grid.Top = 60; grid.Width = 600; grid.Height = 260;
            grid.ReadOnly = true;
            Controls.Add(grid);

            btnToggle.Text = "طي الجدول والرسم البياني";
            btnToggle.Left = 20; btnToggle.Top = 20; btnToggle.Width = 220; btnToggle.Height = 32;
            btnToggle.Click += BtnToggle_Click;
            Controls.Add(btnToggle);

            FillDates();

            List<string> currencies = new List<string>
            { "USD","ILS","JOD","EGP","SAR","AED","KWD","QAR","BHD","OMR","TRY" };
            cmbFrom.Items.AddRange(currencies.ToArray());
            cmbTo.Items.AddRange(currencies.ToArray());
            cmbChart.Items.AddRange(currencies.ToArray());
            cmbFrom.SelectedItem = "USD";
            cmbTo.SelectedItem = "ILS";
            cmbChart.SelectedItem = "ILS";

            cmbDate.Left = 650; cmbDate.Top = 20; cmbDate.Width = 180;
            cmbFrom.Left = 650; cmbFrom.Top = 60; cmbFrom.Width = 85;
            cmbTo.Left = 745; cmbTo.Top = 60; cmbTo.Width = 85;
            txtAmount.Left = 650; txtAmount.Top = 100; txtAmount.Width = 180;
            txtAmount.Text = "100";

            Button btnConvert = new Button { Text = "حوّل", Left = 650, Top = 140, Width = 180, Height = 35 };
            btnConvert.Click += BtnConvert_Click;

            Button btnFav = new Button { Text = "أضف للمفضلة", Left = 650, Top = 185, Width = 180, Height = 35 };
            btnFav.Click += BtnFav_Click;

            Button btnImport = new Button { Text = "استيراد ملف JSON", Left = 650, Top = 230, Width = 180, Height = 35 };
            btnImport.Click += BtnImport_Click;

            lblResult.Left = 650; lblResult.Top = 275; lblResult.Width = 300;
            lstFavorites.Left = 650; lstFavorites.Top = 305; lstFavorites.Width = 180; lstFavorites.Height = 80;

            cmbChart.Left = 20; cmbChart.Top = 340; cmbChart.Width = 120;
            cmbChart.SelectedIndexChanged += (s, e) => { pnlChart.Invalidate(); UpdateStats(); };

            lblStats.Left = 160; lblStats.Top = 345; lblStats.Width = 500;

            pnlChart.Left = 20; pnlChart.Top = 380; pnlChart.Width = 600; pnlChart.Height = 220;
            pnlChart.BackColor = Color.White;
            pnlChart.Paint += PnlChart_Paint;

            Controls.Add(cmbDate); Controls.Add(cmbFrom); Controls.Add(cmbTo);
            Controls.Add(txtAmount); Controls.Add(btnConvert); Controls.Add(btnFav);
            Controls.Add(btnImport); Controls.Add(lblResult); Controls.Add(lstFavorites);
            Controls.Add(cmbChart); Controls.Add(lblStats); Controls.Add(pnlChart);
            UpdateStats();
        }

        private void FillDates()
        {
            cmbDate.Items.Clear();
            foreach (var date in service.Days.Keys)
                cmbDate.Items.Add(date.ToString("yyyy-MM-dd"));
            if (cmbDate.Items.Count > 0) cmbDate.SelectedIndex = 0;
        }

        private void BtnToggle_Click(object sender, EventArgs e)
        {
            bool show = !grid.Visible;
            grid.Visible = show;
            pnlChart.Visible = show;
            cmbChart.Visible = show;
            lblStats.Visible = show;
            btnToggle.Text = show ? "طي الجدول والرسم البياني" : "إظهار الجدول والرسم البياني";
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "JSON Files (*.json)|*.json";
                dlg.Title = "اختر ملف أسعار الصرف";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    service.LoadFile(dlg.FileName);
                    FillDates();
                    FillGrid();
                    UpdateStats();
                    pnlChart.Invalidate();
                    MessageBox.Show("تم استيراد الملف بنجاح");
                }
            }
        }

        private void FillGrid()
        {
            grid.Columns.Clear();
            grid.Columns.Add("Date", "التاريخ");
            grid.Columns.Add("Currency", "العملة");
            grid.Columns.Add("Rate", "السعر مقابل الدولار");
            foreach (var day in service.Days.Values)
                foreach (var rate in day.Rates)
                    grid.Rows.Add(day.Date.ToString("yyyy-MM-dd"), rate.Key, rate.Value);
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("أدخل مبلغًا صحيحًا");
                return;
            }
            DateTime date = DateTime.Parse(cmbDate.SelectedItem.ToString());
            decimal result = service.Convert(date, cmbFrom.SelectedItem.ToString(), cmbTo.SelectedItem.ToString(), amount);
            lblResult.Text = amount + " " + cmbFrom.SelectedItem + " = " + result.ToString("0.0000") + " " + cmbTo.SelectedItem;
        }

        private void BtnFav_Click(object sender, EventArgs e)
        {
            var pair = Tuple.Create(cmbFrom.SelectedItem.ToString(), cmbTo.SelectedItem.ToString());
            service.Favorites.Add(pair);
            lstFavorites.Items.Add(pair.Item1 + " -> " + pair.Item2);
        }

        private void UpdateStats()
        {
            if (cmbChart.SelectedItem == null) return;
            var stats = service.GetStats(cmbChart.SelectedItem.ToString());
            lblStats.Text = "الأدنى: " + stats.Item1 + "  الأعلى: " + stats.Item2 + "  المتوسط: " + stats.Item3.ToString("0.0000");
        }

        private void PnlChart_Paint(object sender, PaintEventArgs e)
        {
            if (cmbChart.SelectedItem == null || service.Days.Count == 0) return;
            string currency = cmbChart.SelectedItem.ToString();
            var stats = service.GetStats(currency);
            decimal min = stats.Item1, max = stats.Item2;
            if (max == min) max = min + 1;

            List<PointF> points = new List<PointF>();
            int i = 0;
            foreach (var day in service.Days.Values)
            {
                float x = 30 + i * (pnlChart.Width - 60) / Math.Max(1, service.Days.Count - 1);
                float y = pnlChart.Height - 30 - (float)((day.GetRate(currency) - min) / (max - min)) * (pnlChart.Height - 60);
                points.Add(new PointF(x, y));
                e.Graphics.DrawString(day.Date.ToString("MM-dd"), Font, Brushes.Black, x - 15, pnlChart.Height - 20);
                i++;
            }
            if (points.Count > 1)
                e.Graphics.DrawLines(new Pen(Color.Blue, 2), points.ToArray());
            foreach (PointF p in points)
                e.Graphics.FillEllipse(Brushes.Red, p.X - 3, p.Y - 3, 6, 6);
        }
    }
}
