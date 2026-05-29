using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace VideoFilms
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.Load += FormMain_Load;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            string xmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "videofilms.xml");
            try
            {
                Database.Initialize(xmlPath);
                LoadFilms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFilms()
        {
            var dt = Database.GetAllFilms();
            dgvFilms.DataSource = dt;
            if (dgvFilms.Columns.Contains("film_id"))
                dgvFilms.Columns["film_id"].Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string kw = txtSearch.Text.Trim();
            var dt = string.IsNullOrEmpty(kw) ? Database.GetAllFilms() : Database.SearchFilms(kw);
            dgvFilms.DataSource = dt;
            if (dgvFilms.Columns.Contains("film_id"))
                dgvFilms.Columns["film_id"].Visible = false;
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadFilms();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && txtSearch.Focused) { btnSearch_Click(null, null); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var f = new FormFilm())
                if (f.ShowDialog() == DialogResult.OK) LoadFilms();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = GetSelectedFilmId();
            if (id <= 0) return;
            using (var f = new FormFilm(id))
                if (f.ShowDialog() == DialogResult.OK) LoadFilms();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedFilmId();
            if (id <= 0) return;
            string title = dgvFilms.CurrentRow?.Cells["Назва"].Value?.ToString() ?? "";
            var r = MessageBox.Show($"Видалити фільм \"{title}\"?", "Підтвердження",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (r == DialogResult.OK) { Database.DeleteFilm(id); LoadFilms(); }
        }

        private int GetSelectedFilmId()
        {
            if (dgvFilms.CurrentRow == null) return 0;
            var dt = dgvFilms.DataSource as DataTable;
            if (dt == null) return 0;
            int idx = dgvFilms.CurrentRow.Index;
            if (idx < 0 || idx >= dt.Rows.Count) return 0;
            return Convert.ToInt32(dt.Rows[idx]["film_id"]);
        }

        private void btnReport1_Click(object sender, EventArgs e)
        {
            lblReportTitle.Text = "Звіт 1: Статистика фільмів за жанрами";
            dgvReport.DataSource = Database.ReportByGenre();
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            lblReportTitle.Text = "Звіт 2: Топ фільмів з рейтингом ≥ 7.0";
            dgvReport.DataSource = Database.ReportTopRated();
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
    }
}
