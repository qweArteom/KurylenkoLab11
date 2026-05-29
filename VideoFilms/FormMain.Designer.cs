namespace VideoFilms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabFilms = new System.Windows.Forms.TabPage();
            this.tabReports = new System.Windows.Forms.TabPage();

            // ── панель пошуку
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();

            // ── таблиця
            this.dgvFilms = new System.Windows.Forms.DataGridView();

            // ── кнопки CRUD
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            // ── звіти
            this.pnlReportButtons = new System.Windows.Forms.Panel();
            this.btnReport1 = new System.Windows.Forms.Button();
            this.btnReport2 = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblReportTitle = new System.Windows.Forms.Label();

            this.tabControl1.SuspendLayout();
            this.tabFilms.SuspendLayout();
            this.tabReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            // ── Form
            this.Text = "Відеофільми — База даних";
            this.Size = new System.Drawing.Size(950, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.tabControl1);

            // ── tabControl1
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.TabPages.Add(this.tabFilms);
            this.tabControl1.TabPages.Add(this.tabReports);

            // ── tabFilms
            this.tabFilms.Text = "Фільми";
            this.tabFilms.Padding = new System.Windows.Forms.Padding(5);
            this.tabFilms.Controls.Add(this.dgvFilms);
            this.tabFilms.Controls.Add(this.pnlSearch);
            this.tabFilms.Controls.Add(this.pnlButtons);

            // ── pnlSearch
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Height = 42;
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(4);
            this.pnlSearch.Controls.Add(this.lblSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.btnShowAll);

            this.lblSearch.Text = "Пошук:";
            this.lblSearch.Location = new System.Drawing.Point(4, 10);
            this.lblSearch.AutoSize = true;

            this.txtSearch.Location = new System.Drawing.Point(60, 7);
            this.txtSearch.Size = new System.Drawing.Size(280, 23);

            this.btnSearch.Text = "Знайти";
            this.btnSearch.Location = new System.Drawing.Point(350, 6);
            this.btnSearch.Size = new System.Drawing.Size(80, 26);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnShowAll.Text = "Всі записи";
            this.btnShowAll.Location = new System.Drawing.Point(440, 6);
            this.btnShowAll.Size = new System.Drawing.Size(90, 26);
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);

            // ── pnlButtons (bottom)
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Height = 42;
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(4);
            this.pnlButtons.Controls.Add(this.btnAdd);
            this.pnlButtons.Controls.Add(this.btnEdit);
            this.pnlButtons.Controls.Add(this.btnDelete);

            this.btnAdd.Text = "➕ Додати";
            this.btnAdd.Location = new System.Drawing.Point(4, 6);
            this.btnAdd.Size = new System.Drawing.Size(100, 28);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnEdit.Text = "✏ Редагувати";
            this.btnEdit.Location = new System.Drawing.Point(114, 6);
            this.btnEdit.Size = new System.Drawing.Size(120, 28);
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnDelete.Text = "🗑 Видалити";
            this.btnDelete.Location = new System.Drawing.Point(244, 6);
            this.btnDelete.Size = new System.Drawing.Size(110, 28);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // ── dgvFilms
            this.dgvFilms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFilms.ReadOnly = true;
            this.dgvFilms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFilms.MultiSelect = false;
            this.dgvFilms.AllowUserToAddRows = false;
            this.dgvFilms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFilms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFilms.RowHeadersVisible = false;
            this.dgvFilms.BackgroundColor = System.Drawing.Color.White;
            this.dgvFilms.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // ── tabReports
            this.tabReports.Text = "Звіти";
            this.tabReports.Padding = new System.Windows.Forms.Padding(5);
            this.tabReports.Controls.Add(this.dgvReport);
            this.tabReports.Controls.Add(this.lblReportTitle);
            this.tabReports.Controls.Add(this.pnlReportButtons);

            // ── pnlReportButtons
            this.pnlReportButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReportButtons.Height = 42;
            this.pnlReportButtons.Padding = new System.Windows.Forms.Padding(4);
            this.pnlReportButtons.Controls.Add(this.btnReport1);
            this.pnlReportButtons.Controls.Add(this.btnReport2);

            this.btnReport1.Text = "📊 Звіт 1: Статистика за жанрами";
            this.btnReport1.Location = new System.Drawing.Point(4, 6);
            this.btnReport1.Size = new System.Drawing.Size(230, 28);
            this.btnReport1.BackColor = System.Drawing.Color.FromArgb(103, 58, 183);
            this.btnReport1.ForeColor = System.Drawing.Color.White;
            this.btnReport1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport1.Click += new System.EventHandler(this.btnReport1_Click);

            this.btnReport2.Text = "⭐ Звіт 2: Топ фільмів за рейтингом";
            this.btnReport2.Location = new System.Drawing.Point(244, 6);
            this.btnReport2.Size = new System.Drawing.Size(240, 28);
            this.btnReport2.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.btnReport2.ForeColor = System.Drawing.Color.White;
            this.btnReport2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport2.Click += new System.EventHandler(this.btnReport2_Click);

            // ── lblReportTitle
            this.lblReportTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReportTitle.Height = 28;
            this.lblReportTitle.Text = "Оберіть звіт";
            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            this.lblReportTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblReportTitle.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);

            // ── dgvReport
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.ReadOnly = true;
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            this.tabControl1.ResumeLayout(false);
            this.tabFilms.ResumeLayout(false);
            this.tabReports.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabFilms;
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.DataGridView dgvFilms;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Panel pnlReportButtons;
        private System.Windows.Forms.Button btnReport1;
        private System.Windows.Forms.Button btnReport2;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblReportTitle;
    }
}
