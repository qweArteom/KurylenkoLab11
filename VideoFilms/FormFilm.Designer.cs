namespace VideoFilms
{
    partial class FormFilm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle      = new System.Windows.Forms.Label();
            this.txtTitle      = new System.Windows.Forms.TextBox();
            this.lblYear       = new System.Windows.Forms.Label();
            this.numYear       = new System.Windows.Forms.NumericUpDown();
            this.lblDuration   = new System.Windows.Forms.Label();
            this.numDuration   = new System.Windows.Forms.NumericUpDown();
            this.lblRating     = new System.Windows.Forms.Label();
            this.numRating     = new System.Windows.Forms.NumericUpDown();
            this.lblGenre      = new System.Windows.Forms.Label();
            this.cmbGenre      = new System.Windows.Forms.ComboBox();
            this.lblDirector   = new System.Windows.Forms.Label();
            this.cmbDirector   = new System.Windows.Forms.ComboBox();
            this.lblDesc       = new System.Windows.Forms.Label();
            this.txtDesc       = new System.Windows.Forms.TextBox();
            this.btnOK         = new System.Windows.Forms.Button();
            this.btnCancel     = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRating)).BeginInit();
            this.SuspendLayout();

            int lx = 12, cx = 140, w = 300, h = 24, gy = 14;
            int row = 14;

            // Title
            this.lblTitle.Text = "Назва фільму:";
            this.lblTitle.Location = new System.Drawing.Point(lx, row + 3);
            this.lblTitle.AutoSize = true;
            this.txtTitle.Location = new System.Drawing.Point(cx, row);
            this.txtTitle.Size = new System.Drawing.Size(w, h);
            row += h + gy;

            // Year
            this.lblYear.Text = "Рік випуску:";
            this.lblYear.Location = new System.Drawing.Point(lx, row + 3);
            this.lblYear.AutoSize = true;
            this.numYear.Location = new System.Drawing.Point(cx, row);
            this.numYear.Size = new System.Drawing.Size(120, h);
            this.numYear.Minimum = 1888;
            this.numYear.Maximum = 2030;
            this.numYear.Value = 2020;
            row += h + gy;

            // Duration
            this.lblDuration.Text = "Тривалість (хв):";
            this.lblDuration.Location = new System.Drawing.Point(lx, row + 3);
            this.lblDuration.AutoSize = true;
            this.numDuration.Location = new System.Drawing.Point(cx, row);
            this.numDuration.Size = new System.Drawing.Size(120, h);
            this.numDuration.Minimum = 1;
            this.numDuration.Maximum = 600;
            this.numDuration.Value = 90;
            row += h + gy;

            // Rating
            this.lblRating.Text = "Рейтинг (0-10):";
            this.lblRating.Location = new System.Drawing.Point(lx, row + 3);
            this.lblRating.AutoSize = true;
            this.numRating.Location = new System.Drawing.Point(cx, row);
            this.numRating.Size = new System.Drawing.Size(120, h);
            this.numRating.Minimum = 0;
            this.numRating.Maximum = 10;
            this.numRating.DecimalPlaces = 1;
            this.numRating.Increment = 0.1m;
            this.numRating.Value = 7;
            row += h + gy;

            // Genre
            this.lblGenre.Text = "Жанр:";
            this.lblGenre.Location = new System.Drawing.Point(lx, row + 3);
            this.lblGenre.AutoSize = true;
            this.cmbGenre.Location = new System.Drawing.Point(cx, row);
            this.cmbGenre.Size = new System.Drawing.Size(w, h);
            this.cmbGenre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            row += h + gy;

            // Director
            this.lblDirector.Text = "Режисер:";
            this.lblDirector.Location = new System.Drawing.Point(lx, row + 3);
            this.lblDirector.AutoSize = true;
            this.cmbDirector.Location = new System.Drawing.Point(cx, row);
            this.cmbDirector.Size = new System.Drawing.Size(w, h);
            this.cmbDirector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            row += h + gy;

            // Description
            this.lblDesc.Text = "Опис:";
            this.lblDesc.Location = new System.Drawing.Point(lx, row + 3);
            this.lblDesc.AutoSize = true;
            this.txtDesc.Location = new System.Drawing.Point(cx, row);
            this.txtDesc.Size = new System.Drawing.Size(w, 80);
            this.txtDesc.Multiline = true;
            this.txtDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            row += 80 + gy + 6;

            // Buttons
            this.btnOK.Text = "Зберегти";
            this.btnOK.Location = new System.Drawing.Point(cx, row);
            this.btnOK.Size = new System.Drawing.Size(100, 30);
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);

            this.btnCancel.Text = "Скасувати";
            this.btnCancel.Location = new System.Drawing.Point(cx + 110, row);
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // Form
            this.Text = "Фільм";
            this.ClientSize = new System.Drawing.Size(470, row + 50);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblTitle, txtTitle,
                lblYear, numYear,
                lblDuration, numDuration,
                lblRating, numRating,
                lblGenre, cmbGenre,
                lblDirector, cmbDirector,
                lblDesc, txtDesc,
                btnOK, btnCancel
            });

            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRating)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblYear, lblDuration, lblRating, lblGenre, lblDirector, lblDesc;
        private System.Windows.Forms.TextBox txtTitle, txtDesc;
        private System.Windows.Forms.NumericUpDown numYear, numDuration, numRating;
        private System.Windows.Forms.ComboBox cmbGenre, cmbDirector;
        private System.Windows.Forms.Button btnOK, btnCancel;
    }
}
