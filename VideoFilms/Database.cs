using System;
using System.Data;
using System.IO;
using System.Xml;

namespace VideoFilms
{
    /// <summary>
    /// База даних на основі XML (без зовнішніх залежностей)
    /// Файл: videofilms.xml у папці програми
    /// </summary>
    public static class Database
    {
        private static string _xmlPath = "";
        private static DataSet _ds = new DataSet("VideoFilms");

        public static void Initialize(string xmlPath)
        {
            _xmlPath = xmlPath;

            // Створити схему
            BuildSchema();

            if (File.Exists(_xmlPath))
            {
                _ds.ReadXml(_xmlPath, XmlReadMode.IgnoreSchema);
            }
            else
            {
                SeedData();
                Save();
            }
        }

        private static void BuildSchema()
        {
            _ds = new DataSet("VideoFilms");

            // genres
            var tg = new DataTable("genres");
            tg.Columns.Add("genre_id",   typeof(int));
            tg.Columns.Add("genre_name", typeof(string));
            tg.PrimaryKey = new[] { tg.Columns["genre_id"] };
            var gcol = tg.Columns["genre_id"];
            gcol.AutoIncrement = true;
            gcol.AutoIncrementSeed = 1;
            gcol.AutoIncrementStep = 1;
            _ds.Tables.Add(tg);

            // directors
            var td = new DataTable("directors");
            td.Columns.Add("director_id", typeof(int));
            td.Columns.Add("full_name",   typeof(string));
            td.Columns.Add("country",     typeof(string));
            td.PrimaryKey = new[] { td.Columns["director_id"] };
            var dcol = td.Columns["director_id"];
            dcol.AutoIncrement = true;
            dcol.AutoIncrementSeed = 1;
            dcol.AutoIncrementStep = 1;
            _ds.Tables.Add(td);

            // films
            var tf = new DataTable("films");
            tf.Columns.Add("film_id",      typeof(int));
            tf.Columns.Add("title",        typeof(string));
            tf.Columns.Add("year",         typeof(int));
            tf.Columns.Add("duration_min", typeof(int));
            tf.Columns.Add("rating",       typeof(double));
            tf.Columns.Add("genre_id",     typeof(int));
            tf.Columns.Add("director_id",  typeof(int));
            tf.Columns.Add("description",  typeof(string));
            tf.PrimaryKey = new[] { tf.Columns["film_id"] };
            var fcol = tf.Columns["film_id"];
            fcol.AutoIncrement = true;
            fcol.AutoIncrementSeed = 1;
            fcol.AutoIncrementStep = 1;
            _ds.Tables.Add(tf);

            // Зв'язки
            _ds.Relations.Add("film_genre",
                _ds.Tables["genres"].Columns["genre_id"],
                _ds.Tables["films"].Columns["genre_id"], false);
            _ds.Relations.Add("film_director",
                _ds.Tables["directors"].Columns["director_id"],
                _ds.Tables["films"].Columns["director_id"], false);
        }

        private static void SeedData()
        {
            var tg = _ds.Tables["genres"];
            foreach (var g in new[] { "Бойовик","Комедія","Драма","Фантастика","Жахи","Мелодрама","Документальний","Анімація" })
                tg.Rows.Add(null, g);

            var td = _ds.Tables["directors"];
            td.Rows.Add(null, "Крістофер Нолан",  "Великобританія");
            td.Rows.Add(null, "Квентін Тарантіно", "США");
            td.Rows.Add(null, "Стівен Спілберг",   "США");
            td.Rows.Add(null, "Люк Бессон",        "Франція");

            var tf = _ds.Tables["films"];
            tf.Rows.Add(null, "Початок",            2010, 148, 8.8, 4, 1, "Злодій, що краде секрети з підсвідомості людей під час сну.");
            tf.Rows.Add(null, "Темний лицар",       2008, 152, 9.0, 1, 1, "Бетмен проти Джокера у місті Готем.");
            tf.Rows.Add(null, "Кримінальне чтиво",  1994, 154, 8.9, 3, 2, "Переплетені історії злочинців Лос-Анджелеса.");
            tf.Rows.Add(null, "Список Шиндлера",    1993, 195, 9.0, 3, 3, "Бізнесмен рятує євреїв під час Голокосту.");
            tf.Rows.Add(null, "Леон",               1994, 110, 8.5, 1, 4, "Кілер-одинак бере під опіку дівчинку-сусідку.");
        }

        public static void Save()
        {
            _ds.WriteXml(_xmlPath, XmlWriteMode.WriteSchema);
        }

        // ── Допоміжник: JOIN через LINQ-to-DataSet ──────────

        private static DataTable FilmsWithJoins(string filter = null)
        {
            var result = new DataTable();
            result.Columns.Add("film_id",          typeof(int));
            result.Columns.Add("Назва",            typeof(string));
            result.Columns.Add("Рік",              typeof(int));
            result.Columns.Add("Тривалість (хв)",  typeof(int));
            result.Columns.Add("Рейтинг",          typeof(double));
            result.Columns.Add("Жанр",             typeof(string));
            result.Columns.Add("Режисер",          typeof(string));
            result.Columns.Add("Опис",             typeof(string));

            var films     = _ds.Tables["films"];
            var genres    = _ds.Tables["genres"];
            var directors = _ds.Tables["directors"];

            foreach (DataRow f in films.Rows)
            {
                if (f.RowState == DataRowState.Deleted) continue;

                string genre   = "";
                string director = "";

                if (!(f["genre_id"] is DBNull))
                {
                    DataRow[] gr = genres.Select($"genre_id = {f["genre_id"]}");
                    if (gr.Length > 0) genre = gr[0]["genre_name"].ToString();
                }
                if (!(f["director_id"] is DBNull))
                {
                    DataRow[] dr = directors.Select($"director_id = {f["director_id"]}");
                    if (dr.Length > 0) director = dr[0]["full_name"].ToString();
                }

                string title = f["title"].ToString();
                // Фільтр пошуку
                if (!string.IsNullOrEmpty(filter))
                {
                    string kw = filter.ToLower();
                    if (!title.ToLower().Contains(kw) &&
                        !director.ToLower().Contains(kw) &&
                        !genre.ToLower().Contains(kw)) continue;
                }

                result.Rows.Add(
                    f["film_id"],
                    title,
                    f["year"]         is DBNull ? (object)DBNull.Value : Convert.ToInt32(f["year"]),
                    f["duration_min"] is DBNull ? (object)DBNull.Value : Convert.ToInt32(f["duration_min"]),
                    f["rating"]       is DBNull ? (object)DBNull.Value : Convert.ToDouble(f["rating"]),
                    genre,
                    director,
                    f["description"].ToString()
                );
            }

            // Сортування за назвою
            result.DefaultView.Sort = "Назва ASC";
            return result.DefaultView.ToTable();
        }

        // ── CRUD Films ──────────────────────────────────────

        public static DataTable GetAllFilms()   => FilmsWithJoins();
        public static DataTable SearchFilms(string kw) => FilmsWithJoins(kw);

        public static DataRow GetFilmById(int filmId)
        {
            DataRow[] rows = _ds.Tables["films"].Select($"film_id = {filmId}");
            return rows.Length > 0 ? rows[0] : null;
        }

        public static void InsertFilm(string title, int year, int duration, double rating,
                                      int genreId, int directorId, string description)
        {
            _ds.Tables["films"].Rows.Add(null, title, year, duration, rating, genreId, directorId, description);
            Save();
        }

        public static void UpdateFilm(int filmId, string title, int year, int duration, double rating,
                                      int genreId, int directorId, string description)
        {
            DataRow[] rows = _ds.Tables["films"].Select($"film_id = {filmId}");
            if (rows.Length == 0) return;
            var row = rows[0];
            row["title"]        = title;
            row["year"]         = year;
            row["duration_min"] = duration;
            row["rating"]       = rating;
            row["genre_id"]     = genreId;
            row["director_id"]  = directorId;
            row["description"]  = description;
            Save();
        }

        public static void DeleteFilm(int filmId)
        {
            DataRow[] rows = _ds.Tables["films"].Select($"film_id = {filmId}");
            if (rows.Length > 0) { rows[0].Delete(); _ds.Tables["films"].AcceptChanges(); }
            Save();
        }

        // ── Довідники ────────────────────────────────────────

        public static DataTable GetGenres()    => _ds.Tables["genres"];
        public static DataTable GetDirectors()
        {
            var dt = new DataTable();
            dt.Columns.Add("director_id", typeof(int));
            dt.Columns.Add("display",     typeof(string));
            foreach (DataRow r in _ds.Tables["directors"].Rows)
            {
                string country = r["country"] is DBNull ? "" : r["country"].ToString();
                dt.Rows.Add(r["director_id"], $"{r["full_name"]} ({country})");
            }
            return dt;
        }

        // ── Звіти ────────────────────────────────────────────

        public static DataTable ReportByGenre()
        {
            var result = new DataTable();
            result.Columns.Add("Жанр",              typeof(string));
            result.Columns.Add("Кількість фільмів", typeof(int));
            result.Columns.Add("Середній рейтинг",  typeof(double));

            foreach (DataRow g in _ds.Tables["genres"].Rows)
            {
                int gid = Convert.ToInt32(g["genre_id"]);
                DataRow[] films = _ds.Tables["films"].Select($"genre_id = {gid}");
                double avgRating = 0;
                int count = 0;
                foreach (var f in films)
                {
                    if (!(f["rating"] is DBNull)) { avgRating += Convert.ToDouble(f["rating"]); count++; }
                }
                result.Rows.Add(
                    g["genre_name"],
                    films.Length,
                    count > 0 ? Math.Round(avgRating / count, 2) : (object)DBNull.Value);
            }
            result.DefaultView.Sort = "Кількість фільмів DESC";
            return result.DefaultView.ToTable();
        }

        public static DataTable ReportTopRated()
        {
            var result = new DataTable();
            result.Columns.Add("Назва",    typeof(string));
            result.Columns.Add("Рік",      typeof(int));
            result.Columns.Add("Рейтинг",  typeof(double));
            result.Columns.Add("Жанр",     typeof(string));
            result.Columns.Add("Режисер",  typeof(string));

            var films     = _ds.Tables["films"];
            var genres    = _ds.Tables["genres"];
            var directors = _ds.Tables["directors"];

            foreach (DataRow f in films.Rows)
            {
                if (f.RowState == DataRowState.Deleted) continue;
                if (f["rating"] is DBNull) continue;
                if (Convert.ToDouble(f["rating"]) < 7.0) continue;

                string genre = "", director = "";
                if (!(f["genre_id"] is DBNull))
                {
                    var gr = genres.Select($"genre_id = {f["genre_id"]}");
                    if (gr.Length > 0) genre = gr[0]["genre_name"].ToString();
                }
                if (!(f["director_id"] is DBNull))
                {
                    var dr = directors.Select($"director_id = {f["director_id"]}");
                    if (dr.Length > 0) director = dr[0]["full_name"].ToString();
                }
                result.Rows.Add(f["title"],
                    f["year"] is DBNull ? (object)DBNull.Value : Convert.ToInt32(f["year"]),
                    Convert.ToDouble(f["rating"]), genre, director);
            }
            result.DefaultView.Sort = "Рейтинг DESC";
            return result.DefaultView.ToTable();
        }
    }
}
