using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class MainForm : Form
    {
        private CurrencyService service = new CurrencyService();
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

        public MainForm()
        {
            Text = "Currency Converter";
            Width = 1000;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;

            LoadData();
            BuildControls();
            FillGrid();
        }

        private void LoadData()
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(folder)) folder = AppDomain.CurrentDomain.BaseDirectory;
            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                service.LoadFile(file);
            }
        }        private void BuildControls()
        {
            grid.Left = 20; grid.Top = 20; grid.Width = 600; grid.Height = 300;
            grid.ReadOnly = true;
            Controls.Add(grid);

            foreach (var date in service.Days.Keys)
                cmbDate.Items.Add(date.ToString("yyyy-MM-dd"));
            if (cmbDate.Items.Count > 0) cmbDate.SelectedIndex = 0;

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

            Button btnConvert = new Button { Text = "Convert", Left = 650, Top = 140, Width = 180, Height = 35 };
            btnConvert.Click += BtnConvert_Click;

            Button btnFav = new Button { Text = "Add to Favorites", Left = 650, Top = 185, Width = 180, Height = 35 };
            btnFav.Click += BtnFav_Click;

            lblResult.Left = 650; lblResult.Top = 230; lblResult.Width = 300;
            lstFavorites.Left = 650; lstFavorites.Top = 260; lstFavorites.Width = 180; lstFavorites.Height = 80;

            cmbChart.Left = 20; cmbChart.Top = 340; cmbChart.Width = 120;
            cmbChart.SelectedIndexChanged += (s, e) => { pnlChart.Invalidate(); UpdateStats(); };

            lblStats.Left = 160; lblStats.Top = 345; lblStats.Width = 500;

            pnlChart.Left = 20; pnlChart.Top = 380; pnlChart.Width = 600; pnlChart.Height = 220;
            pnlChart.BackColor = Color.White;
            pnlChart.Paint += PnlChart_Paint;

            Controls.Add(cmbDate); Controls.Add(cmbFrom); Controls.Add(cmbTo);
            Controls.Add(txtAmount); Controls.Add(btnConvert); Controls.Add(btnFav);
            Controls.Add(lblResult); Controls.Add(lstFavorites);
            Controls.Add(cmbChart); Controls.Add(lblStats); Controls.Add(pnlChart);
            UpdateStats();
        }

        private void FillGrid()
        {
            grid.Columns.Add("Date", "Date");
            grid.Columns.Add("Currency", "Currency");
            grid.Columns.Add("Rate", "Rate vs USD");
            foreach (var day in service.Days.Values)
            {
                foreach (var rate in day.Rates)
                {
                    grid.Rows.Add(day.Date.ToString("yyyy-MM-dd"), rate.Key, rate.Value);
                }
            }
        }        private void BtnConvert_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("Enter a valid amount");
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
            lblStats.Text = "Min: " + stats.Item1 + "  Max: " + stats.Item2 + "  Avg: " + stats.Item3.ToString("0.0000");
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