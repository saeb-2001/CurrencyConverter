using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public abstract class BaseForm : Form
    {
        protected virtual string ScreenTitle { get { return "نظام تحويل العملات"; } }

        protected BaseForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 11);
        }
    }

    public class MainForm : BaseForm
    {
        protected override string ScreenTitle { get { return "نظام تحويل العملات - الشاشة الرئيسية"; } }
        public bool LoggedOut { get; private set; }

        private ICurrencyService service = new CurrencyService();
        private Panel sidebar = new Panel();
        private Panel content = new Panel();
        private Panel pnlHome = new Panel();
        private Panel pnlRates = new Panel();
        private Panel pnlConvert = new Panel();
        private Panel pnlFavorites = new Panel();
        private Panel pnlAnalysis = new Panel();
        private List<Button> navButtons = new List<Button>();
        private bool collapsed = false;
        private bool loading = true;

        private ComboBox cmbDate = new ComboBox();
        private DataGridView gridRates = new DataGridView();
        private Label lblRatesInfo = new Label();

        private ComboBox cmbFrom = new ComboBox();
        private ComboBox cmbTo = new ComboBox();
        private TextBox txtAmount = new TextBox();
        private TextBox txtResult = new TextBox();
        private Label lblLatest = new Label();
        private Label lblUnitRate = new Label();

        private DataGridView gridFav = new DataGridView();

        private ComboBox cmbFromDate = new ComboBox();
        private ComboBox cmbToDate = new ComboBox();
        private ComboBox cmbChart = new ComboBox();
        private Label lblStats = new Label();
        private Panel pnlChart = new Panel();
        private List<KeyValuePair<DateTime, decimal>> chartData = new List<KeyValuePair<DateTime, decimal>>();

        private Dictionary<string, string> names = new Dictionary<string, string>
        {
            {"USD","الدولار الأمريكي"},{"ILS","الشيكل"},{"JOD","الدينار الأردني"},
            {"EGP","الجنيه المصري"},{"SAR","الريال السعودي"},{"AED","الدرهم الإماراتي"},
            {"KWD","الدينار الكويتي"},{"QAR","الريال القطري"},{"BHD","الدينار البحريني"},
            {"OMR","الريال العماني"},{"TRY","الليرة التركية"}
        };

        public MainForm()
        {
            Text = ScreenTitle;
            Width = 1050;
            Height = 700;
            LoadData();
            BuildSidebar();
            BuildContent();
            BuildHome();
            BuildRates();
            BuildConvert();
            BuildFavorites();
            BuildAnalysis();
            loading = false;
            ShowPanel(pnlHome);
        }

        private void LoadData()
        {
            try
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                if (!Directory.Exists(folder)) folder = AppDomain.CurrentDomain.BaseDirectory;
                foreach (string file in Directory.GetFiles(folder, "*.json"))
                {
                    try { service.LoadFile(file); } catch { }
                }
            }
            catch { }
        }

        private Button NavButton(string text, int top, EventHandler click)
        {
            Button b = new Button { Text = text, Left = 10, Top = top, Width = 160, Height = 42 };
            b.Click += click;
            sidebar.Controls.Add(b);
            navButtons.Add(b);
            return b;
        }

        private void BuildSidebar()
        {
            sidebar.Left = 0; sidebar.Top = 0; sidebar.Width = 185; sidebar.Height = 700;
            sidebar.BackColor = Color.FromArgb(230, 238, 250);
            Controls.Add(sidebar);

            NavButton("☰ طي القائمة", 15, BtnToggle_Click);
            NavButton("الرئيسية", 75, (s, e) => ShowPanel(pnlHome));
            NavButton("أسعار العملات", 130, (s, e) => ShowPanel(pnlRates));
            NavButton("تحويل العملات", 185, (s, e) => { RefreshConvert(); ShowPanel(pnlConvert); });
            NavButton("المفضلة", 240, (s, e) => { FillFavorites(); ShowPanel(pnlFavorites); });
            NavButton("التحليل التاريخي", 295, (s, e) => ShowPanel(pnlAnalysis));
            NavButton("تسجيل الخروج", 350, BtnLogout_Click);
        }

        private void BuildContent()
        {
            content.Left = 190; content.Top = 0; content.Width = 845; content.Height = 700;
            Controls.Add(content);
            foreach (Panel p in new Panel[] { pnlHome, pnlRates, pnlConvert, pnlFavorites, pnlAnalysis })
            {
                p.Dock = DockStyle.Fill;
                content.Controls.Add(p);
            }
        }

        private void ShowPanel(Panel panel)
        {
            foreach (Panel p in new Panel[] { pnlHome, pnlRates, pnlConvert, pnlFavorites, pnlAnalysis })
                p.Visible = (p == panel);
            panel.BringToFront();
        }

        private void BtnToggle_Click(object sender, EventArgs e)
        {
            collapsed = !collapsed;
            sidebar.Width = collapsed ? 60 : 185;
            content.Left = collapsed ? 65 : 190;
            content.Width = collapsed ? 970 : 845;
            string[] full = { "☰ طي القائمة", "الرئيسية", "أسعار العملات", "تحويل العملات", "المفضلة", "التحليل التاريخي", "تسجيل الخروج" };
            string[] icons = { "☰", "⌂", "▦", "⇄", "★", "↗", "⎋" };
            for (int i = 0; i < navButtons.Count; i++)
            {
                navButtons[i].Width = collapsed ? 42 : 160;
                navButtons[i].Text = collapsed ? icons[i] : full[i];
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            service.Favorites.Clear();
            LoggedOut = true;
            Close();
        }

        private Label MakeLabel(Panel parent, string text, int left, int top, int width)
        {
            Label l = new Label { Text = text, Left = left, Top = top, Width = width, Height = 30 };
            parent.Controls.Add(l);
            return l;
        }

        private void BuildHome()
        {
            MakeLabel(pnlHome, "مرحبًا بك في نظام تحويل العملات", 40, 50, 600).Font = new Font("Segoe UI", 20, FontStyle.Bold);
            MakeLabel(pnlHome, "استعرض أسعار الصرف اليومية من ملفات JSON، وحوّل المبالغ بين العملات،", 40, 120, 700);
            MakeLabel(pnlHome, "واحفظ أزواج التحويل المفضلة، وحلّل تغير الأسعار تاريخيًا مقابل الدولار.", 40, 155, 700);
            MakeLabel(pnlHome, "اختر الشاشة المطلوبة من القائمة الجانبية.", 40, 210, 700);
        }

        private void BuildRates()
        {
            MakeLabel(pnlRates, "أسعار العملات", 30, 20, 300).Font = new Font("Segoe UI", 18, FontStyle.Bold);
            MakeLabel(pnlRates, "التاريخ:", 30, 75, 70);
            cmbDate.Left = 105; cmbDate.Top = 72; cmbDate.Width = 160;
            cmbDate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDate.SelectedIndexChanged += (s, e) => { if (!loading) FillRates(); };
            pnlRates.Controls.Add(cmbDate);

            Button btnImport = new Button { Text = "استيراد JSON", Left = 285, Top = 70, Width = 160, Height = 35 };
            btnImport.Click += BtnImport_Click;
            pnlRates.Controls.Add(btnImport);

            lblRatesInfo.Left = 30; lblRatesInfo.Top = 120; lblRatesInfo.Width = 700;
            pnlRates.Controls.Add(lblRatesInfo);

            gridRates.Left = 30; gridRates.Top = 155; gridRates.Width = 560; gridRates.Height = 430;
            gridRates.ReadOnly = true;
            gridRates.AllowUserToAddRows = false;
            gridRates.AllowUserToDeleteRows = false;
            gridRates.AutoGenerateColumns = false;
            gridRates.RowHeadersVisible = false;
            gridRates.Columns.Add("Symbol", "الرمز");
            gridRates.Columns.Add("Currency", "العملة");
            gridRates.Columns.Add("Rate", "لكل دولار");
            pnlRates.Controls.Add(gridRates);

            FillDates();
            FillRates();
        }

        private void FillDates()
        {
            string selected = cmbDate.SelectedItem == null ? null : cmbDate.SelectedItem.ToString();
            cmbDate.Items.Clear();
            cmbFromDate.Items.Clear();
            cmbToDate.Items.Clear();
            foreach (var date in service.Days.Keys)
            {
                string d = date.ToString("yyyy-MM-dd");
                cmbDate.Items.Add(d);
                cmbFromDate.Items.Add(d);
                cmbToDate.Items.Add(d);
            }
            if (cmbDate.Items.Count > 0)
            {
                cmbDate.SelectedIndex = selected != null && cmbDate.Items.Contains(selected)
                    ? cmbDate.Items.IndexOf(selected) : cmbDate.Items.Count - 1;
                cmbFromDate.SelectedIndex = 0;
                cmbToDate.SelectedIndex = cmbToDate.Items.Count - 1;
            }
        }

        private void FillRates()
        {
            gridRates.Rows.Clear();
            if (cmbDate.SelectedItem == null)
            {
                lblRatesInfo.Text = "لا توجد أسعار متاحة، استورد ملف JSON أولًا.";
                return;
            }
            DateTime date = DateTime.Parse(cmbDate.SelectedItem.ToString());
            ExchangeRateDay day = service.Days[date];
            foreach (var rate in day.Rates)
            {
                string name = names.ContainsKey(rate.Key) ? names[rate.Key] : rate.Key;
                gridRates.Rows.Add(rate.Key, name, rate.Value.ToString("0.0000"));
            }
            lblRatesInfo.Text = "تاريخ البيانات: " + date.ToString("yyyy-MM-dd") +
                "   عدد العملات: " + day.Rates.Count;
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "JSON Files (*.json)|*.json";
                dlg.Title = "اختر ملفات أسعار الصرف";
                dlg.Multiselect = true;
                if (dlg.ShowDialog() != DialogResult.OK) return;

                int ok = 0;
                List<string> failed = new List<string>();
                foreach (string file in dlg.FileNames)
                {
                    try { service.LoadFile(file); ok++; }
                    catch { failed.Add(Path.GetFileName(file)); }
                }
                FillDates();
                FillRates();
                RefreshConvert();
                FillChartCurrencies();
                string msg = "تم استيراد " + ok + " ملف بنجاح.";
                if (failed.Count > 0) msg += "\nفشل قراءة: " + string.Join(", ", failed.ToArray());
                MessageBox.Show(msg);
            }
        }

        private DateTime LatestDate()
        {
            DateTime latest = DateTime.MinValue;
            foreach (var d in service.Days.Keys) latest = d;
            return latest;
        }

        private void BuildConvert()
        {
            MakeLabel(pnlConvert, "تحويل العملات", 30, 20, 300).Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblLatest.Left = 30; lblLatest.Top = 70; lblLatest.Width = 600;
            pnlConvert.Controls.Add(lblLatest);

            MakeLabel(pnlConvert, "من عملة:", 30, 120, 90);
            cmbFrom.Left = 125; cmbFrom.Top = 117; cmbFrom.Width = 120;
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrom.SelectedIndexChanged += (s, e) => { if (!loading) DoConvert(false); };
            pnlConvert.Controls.Add(cmbFrom);

            Button btnSwap = new Button { Text = "⇄ تبديل", Left = 260, Top = 115, Width = 100, Height = 35 };
            btnSwap.Click += BtnSwap_Click;
            pnlConvert.Controls.Add(btnSwap);

            MakeLabel(pnlConvert, "إلى عملة:", 380, 120, 90);
            cmbTo.Left = 475; cmbTo.Top = 117; cmbTo.Width = 120;
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTo.SelectedIndexChanged += (s, e) => { if (!loading) DoConvert(false); };
            pnlConvert.Controls.Add(cmbTo);

            MakeLabel(pnlConvert, "المبلغ:", 30, 175, 90);
            txtAmount.Left = 125; txtAmount.Top = 172; txtAmount.Width = 160;
            txtAmount.Text = "100";
            txtAmount.TextChanged += (s, e) => { if (!loading) DoConvert(false); };
            pnlConvert.Controls.Add(txtAmount);

            MakeLabel(pnlConvert, "الناتج:", 380, 175, 90);
            txtResult.Left = 475; txtResult.Top = 172; txtResult.Width = 160;
            txtResult.ReadOnly = true;
            pnlConvert.Controls.Add(txtResult);

            Button btnConvert = new Button { Text = "حوّل", Left = 125, Top = 230, Width = 160, Height = 40 };
            btnConvert.Click += (s, e) => DoConvert(true);
            pnlConvert.Controls.Add(btnConvert);

            Button btnFav = new Button { Text = "إضافة للمفضلة", Left = 310, Top = 230, Width = 160, Height = 40 };
            btnFav.Click += BtnFav_Click;
            pnlConvert.Controls.Add(btnFav);

            lblUnitRate.Left = 30; lblUnitRate.Top = 295; lblUnitRate.Width = 650;
            pnlConvert.Controls.Add(lblUnitRate);

            RefreshConvert();
        }

        private void RefreshConvert()
        {
            if (service.Days.Count == 0)
            {
                lblLatest.Text = "لا توجد أسعار متاحة.";
                return;
            }
            DateTime latest = LatestDate();
            lblLatest.Text = "يتم التحويل بأحدث أسعار متاحة بتاريخ: " + latest.ToString("yyyy-MM-dd");
            string from = cmbFrom.SelectedItem == null ? "USD" : cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem == null ? "ILS" : cmbTo.SelectedItem.ToString();
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();
            foreach (string code in service.Days[latest].Rates.Keys)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }
            cmbFrom.SelectedItem = cmbFrom.Items.Contains(from) ? from : "USD";
            cmbTo.SelectedItem = cmbTo.Items.Contains(to) ? to : "ILS";
            DoConvert(false);
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
            DoConvert(false);
        }

        private void DoConvert(bool showErrors)
        {
            if (service.Days.Count == 0 || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount) || amount < 0)
            {
                txtResult.Text = "";
                lblUnitRate.Text = "";
                if (showErrors) MessageBox.Show("أدخل مبلغًا رقميًا غير سالب.");
                return;
            }
            DateTime latest = LatestDate();
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();
            decimal result = service.Convert(latest, from, to, amount);
            decimal unit = service.Convert(latest, from, to, 1);
            txtResult.Text = result.ToString("0.0000");
            lblUnitRate.Text = "سعر الصرف: 1 " + from + " = " + unit.ToString("0.0000") + " " + to;
        }

        private void BtnFav_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            var pair = Tuple.Create(cmbFrom.SelectedItem.ToString(), cmbTo.SelectedItem.ToString());
            if (service.Favorites.Contains(pair))
            {
                MessageBox.Show("هذا الزوج موجود أصلًا في المفضلة.");
                return;
            }
            service.Favorites.Add(pair);
            MessageBox.Show("تمت إضافة الزوج إلى المفضلة.");
        }

        private void BuildFavorites()
        {
            MakeLabel(pnlFavorites, "التحويلات المفضلة", 30, 20, 350).Font = new Font("Segoe UI", 18, FontStyle.Bold);

            gridFav.Left = 30; gridFav.Top = 80; gridFav.Width = 420; gridFav.Height = 380;
            gridFav.ReadOnly = true;
            gridFav.AllowUserToAddRows = false;
            gridFav.AllowUserToDeleteRows = false;
            gridFav.AutoGenerateColumns = false;
            gridFav.RowHeadersVisible = false;
            gridFav.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFav.Columns.Add("From", "من عملة");
            gridFav.Columns.Add("To", "إلى عملة");
            gridFav.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) UseFavorite(e.RowIndex); };
            pnlFavorites.Controls.Add(gridFav);

            Button btnUse = new Button { Text = "استخدام الزوج", Left = 30, Top = 480, Width = 180, Height = 40 };
            btnUse.Click += (s, e) =>
            {
                if (gridFav.CurrentRow != null) UseFavorite(gridFav.CurrentRow.Index);
            };
            pnlFavorites.Controls.Add(btnUse);

            Button btnDelete = new Button { Text = "حذف المحدد", Left = 230, Top = 480, Width = 180, Height = 40 };
            btnDelete.Click += BtnDeleteFav_Click;
            pnlFavorites.Controls.Add(btnDelete);

            FillFavorites();
        }

        private void FillFavorites()
        {
            gridFav.Rows.Clear();
            foreach (var pair in service.Favorites)
                gridFav.Rows.Add(pair.Item1, pair.Item2);
        }

        private void UseFavorite(int row)
        {
            if (row < 0 || row >= service.Favorites.Count) return;
            RefreshConvert();
            cmbFrom.SelectedItem = service.Favorites[row].Item1;
            cmbTo.SelectedItem = service.Favorites[row].Item2;
            DoConvert(false);
            ShowPanel(pnlConvert);
        }

        private void BtnDeleteFav_Click(object sender, EventArgs e)
        {
            if (gridFav.CurrentRow == null)
            {
                MessageBox.Show("اختر زوجًا أولًا.");
                return;
            }
            service.Favorites.RemoveAt(gridFav.CurrentRow.Index);
            FillFavorites();
        }

        private void BuildAnalysis()
        {
            MakeLabel(pnlAnalysis, "التحليل التاريخي", 30, 20, 350).Font = new Font("Segoe UI", 18, FontStyle.Bold);

            MakeLabel(pnlAnalysis, "من تاريخ:", 30, 80, 90);
            cmbFromDate.Left = 125; cmbFromDate.Top = 77; cmbFromDate.Width = 150;
            cmbFromDate.DropDownStyle = ComboBoxStyle.DropDownList;
            pnlAnalysis.Controls.Add(cmbFromDate);

            MakeLabel(pnlAnalysis, "إلى تاريخ:", 300, 80, 90);
            cmbToDate.Left = 395; cmbToDate.Top = 77; cmbToDate.Width = 150;
            cmbToDate.DropDownStyle = ComboBoxStyle.DropDownList;
            pnlAnalysis.Controls.Add(cmbToDate);

            MakeLabel(pnlAnalysis, "العملة:", 30, 130, 90);
            cmbChart.Left = 125; cmbChart.Top = 127; cmbChart.Width = 150;
            cmbChart.DropDownStyle = ComboBoxStyle.DropDownList;
            pnlAnalysis.Controls.Add(cmbChart);

            Button btnShow = new Button { Text = "عرض الرسم", Left = 300, Top = 125, Width = 150, Height = 38 };
            btnShow.Click += BtnShowChart_Click;
            pnlAnalysis.Controls.Add(btnShow);

            lblStats.Left = 30; lblStats.Top = 180; lblStats.Width = 750;
            pnlAnalysis.Controls.Add(lblStats);

            pnlChart.Left = 30; pnlChart.Top = 220; pnlChart.Width = 740; pnlChart.Height = 360;
            pnlChart.BackColor = Color.White;
            pnlChart.BorderStyle = BorderStyle.FixedSingle;
            pnlChart.Paint += PnlChart_Paint;             pnlAnalysis.Controls.Add(pnlChart);

            FillDates();
            FillChartCurrencies();
        }

        private void FillChartCurrencies()
        {
            string selected = cmbChart.SelectedItem == null ? "ILS" : cmbChart.SelectedItem.ToString();
            cmbChart.Items.Clear();
            if (service.Days.Count > 0)
            {
                foreach (string code in service.Days[LatestDate()].Rates.Keys)
                    if (code != "USD") cmbChart.Items.Add(code);
            }
            if (cmbChart.Items.Count > 0)
                cmbChart.SelectedItem = cmbChart.Items.Contains(selected) ? selected : cmbChart.Items[0];
        }

        private void BtnShowChart_Click(object sender, EventArgs e)
        {
            chartData.Clear();
            if (cmbFromDate.SelectedItem == null || cmbToDate.SelectedItem == null || cmbChart.SelectedItem == null)
            {
                lblStats.Text = "لا توجد بيانات متاحة.";
                pnlChart.Invalidate();
                return;
            }
            DateTime from = DateTime.Parse(cmbFromDate.SelectedItem.ToString());
            DateTime to = DateTime.Parse(cmbToDate.SelectedItem.ToString());
            if (from > to)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية أو يساويه.");
                return;
            }
            string currency = cmbChart.SelectedItem.ToString();
            foreach (var day in service.Days.Values)
            {
                if (day.Date >= from && day.Date <= to && day.Rates.ContainsKey(currency))
                    chartData.Add(new KeyValuePair<DateTime, decimal>(day.Date, day.GetRate(currency)));
            }
            if (chartData.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات لهذه العملة في الفترة المحددة.";
                pnlChart.Invalidate();
                return;
            }
            decimal min = decimal.MaxValue, max = decimal.MinValue, sum = 0;
            foreach (var point in chartData)
            {
                if (point.Value < min) min = point.Value;
                if (point.Value > max) max = point.Value;
                sum += point.Value;
            }
            decimal avg = sum / chartData.Count;
            lblStats.Text = "عدد الأيام: " + chartData.Count +
                "   أدنى سعر: " + min.ToString("0.0000") +
                "   أعلى سعر: " + max.ToString("0.0000") +
                "   المتوسط: " + avg.ToString("0.0000");
            pnlChart.Invalidate();
        }

        private void PnlChart_Paint(object sender, PaintEventArgs e)
        {
            if (chartData.Count == 0)
            {
                e.Graphics.DrawString("اختر الفترة والعملة ثم اضغط عرض الرسم", Font, Brushes.Gray, 30, 30);
                return;
            }
            decimal min = decimal.MaxValue, max = decimal.MinValue;
            foreach (var point in chartData)
            {
                if (point.Value < min) min = point.Value;
                if (point.Value > max) max = point.Value;
            }
            if (max == min) max = min + 1;

            int left = 60, right = pnlChart.Width - 40, top = 30, bottom = pnlChart.Height - 50;
            e.Graphics.DrawLine(Pens.Gray, left, top, left, bottom);
            e.Graphics.DrawLine(Pens.Gray, left, bottom, right, bottom);
            e.Graphics.DrawString(max.ToString("0.0000"), Font, Brushes.Black, 2, top - 8);
            e.Graphics.DrawString(min.ToString("0.0000"), Font, Brushes.Black, 2, bottom - 8);

            List<PointF> points = new List<PointF>();
            for (int i = 0; i < chartData.Count; i++)
            {
                float x = chartData.Count == 1 ? (left + right) / 2
                    : left + i * (right - left) / (float)(chartData.Count - 1);
                float y = bottom - (float)((chartData[i].Value - min) / (max - min)) * (bottom - top);
                points.Add(new PointF(x, y));
                e.Graphics.DrawString(chartData[i].Key.ToString("MM-dd"), Font, Brushes.Black, x - 18, bottom + 8);
            }
            if (points.Count > 1)
                e.Graphics.DrawLines(new Pen(Color.Blue, 2), points.ToArray());
            foreach (PointF p in points)
                e.Graphics.FillEllipse(Brushes.Red, p.X - 4, p.Y - 4, 8, 8);
        }
    }
}
       
