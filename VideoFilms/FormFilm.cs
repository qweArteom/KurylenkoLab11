using System;
using System.Data;
using System.Windows.Forms;

namespace VideoFilms
{
    public partial class FormFilm : Form
    {
        private readonly int _filmId;

        public FormFilm()
        {
            InitializeComponent();
            _filmId = 0;
            this.Text = "Додати фільм";
            this.Load += FormFilm_Load;
        }

        public FormFilm(int filmId)
        {
            InitializeComponent();
            _filmId = filmId;
            this.Text = "Редагувати фільм";
            this.Load += FormFilm_Load;
        }

        private void FormFilm_Load(object sender, EventArgs e)
        {
            // Жанри
            var genres = Database.GetGenres();
            cmbGenre.DataSource    = genres;
            cmbGenre.DisplayMember = "genre_name";
            cmbGenre.ValueMember   = "genre_id";

            // Режисери
            var directors = Database.GetDirectors();
            cmbDirector.DataSource    = directors;
            cmbDirector.DisplayMember = "display";
            cmbDirector.ValueMember   = "director_id";

            if (_filmId > 0) FillForm();
        }

        private void FillForm()
        {
            DataRow row = Database.GetFilmById(_filmId);
            if (row == null) return;

            txtTitle.Text     = row["title"].ToString();
            numYear.Value     = row["year"]         is DBNull ? 2000 : Convert.ToDecimal(row["year"]);
            numDuration.Value = row["duration_min"] is DBNull ? 90   : Convert.ToDecimal(row["duration_min"]);
            numRating.Value   = row["rating"]       is DBNull ? 7    : Convert.ToDecimal(row["rating"]);
            txtDesc.Text      = row["description"].ToString();

            if (!(row["genre_id"]    is DBNull)) cmbGenre.SelectedValue    = Convert.ToInt32(row["genre_id"]);
            if (!(row["director_id"] is DBNull)) cmbDirector.SelectedValue = Convert.ToInt32(row["director_id"]);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введіть назву фільму.", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus(); return;
            }

            int genreId    = cmbGenre.SelectedValue    != null ? Convert.ToInt32(cmbGenre.SelectedValue)    : 0;
            int directorId = cmbDirector.SelectedValue != null ? Convert.ToInt32(cmbDirector.SelectedValue) : 0;

            try
            {
                if (_filmId == 0)
                    Database.InsertFilm(txtTitle.Text.Trim(), (int)numYear.Value,
                        (int)numDuration.Value, (double)numRating.Value,
                        genreId, directorId, txtDesc.Text.Trim());
                else
                    Database.UpdateFilm(_filmId, txtTitle.Text.Trim(), (int)numYear.Value,
                        (int)numDuration.Value, (double)numRating.Value,
                        genreId, directorId, txtDesc.Text.Trim());

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
