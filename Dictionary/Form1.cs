using Microsoft.Data.Sqlite;
namespace Dictionary
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Englsih_TextChanged(object sender, EventArgs e)
        {

        }

        private void Монгол_TextChanged(object sender, EventArgs e)
        {

        }

        private void Russian_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void haih_Click(object sender, EventArgs e)
        {
            try
            {
                string zam = Path.Combine(
                    AppContext.BaseDirectory, "words (1).db");

                using var holbolt = new SqliteConnection(
                    $"Data Source={zam}");

                holbolt.Open();

                string sql = @"SELECT eng, mon, rus FROM words
                   WHERE eng = @eng OR mon = @mon OR rus = @rus
                   LIMIT 1";

                using var command = new SqliteCommand(sql, holbolt);

                command.Parameters.AddWithValue("@eng", English.Text.Trim());
                command.Parameters.AddWithValue("@mon", Монгол.Text.Trim());
                command.Parameters.AddWithValue("@rus", Russian.Text.Trim());

                using var result = command.ExecuteReader();

                if (result.Read())
                {
                    English.Text = result.GetString(0);
                    Монгол.Text = result.GetString(1);
                    Russian.Text = result.GetString(2);
                }
                else
                {
                    MessageBox.Show("Үг олдсонгүй!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        private void nemeh_Click(object sender, EventArgs e)
        {
            if (English.Text.Trim() == "" ||
            Монгол.Text.Trim() == "" ||
            Russian.Text.Trim() == "")
            {
                MessageBox.Show("Гурван талбарыг бүгдийг бөглөнө үү!");
                return;
            }

            try
            {
                string zam = Path.Combine(
                    AppContext.BaseDirectory, "words (1).db");

                using var holbolt = new SqliteConnection(
                    $"Data Source={zam}");

                holbolt.Open();

                string sql = "INSERT INTO words (eng, mon, rus) VALUES (@eng, @mon, @rus)";

                using var command = new SqliteCommand(sql, holbolt);
                command.Parameters.AddWithValue("@eng", English.Text.Trim());
                command.Parameters.AddWithValue("@mon", Монгол.Text.Trim());
                command.Parameters.AddWithValue("@rus", Russian.Text.Trim());

                command.ExecuteNonQuery();

                MessageBox.Show("Үг амжилттай нэмэгдлээ!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        private void zasah_Click(object sender, EventArgs e)
        {
            if (English.Text.Trim() == "")
            {
                MessageBox.Show("Засах үгийн англи нэрийг оруулна уу!");
                return;
            }

            try
            {
                string zam = Path.Combine(
                    AppContext.BaseDirectory, "words (1).db");

                using var holbolt = new SqliteConnection($"Data Source={zam}");
                holbolt.Open();

                string sql = @"UPDATE words
                   SET mon = @mon, rus = @rus
                   WHERE eng = @eng";

                using var command = new SqliteCommand(sql, holbolt);

                command.Parameters.AddWithValue("@eng", English.Text.Trim());
                command.Parameters.AddWithValue("@mon", Монгол.Text.Trim());
                command.Parameters.AddWithValue("@rus", Russian.Text.Trim());

                int too = command.ExecuteNonQuery();

                if (too > 0)
                    MessageBox.Show("Үг амжилттай засагдлаа!");
                else
                    MessageBox.Show("Засах үг олдсонгүй!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        private void ustgah_Click(object sender, EventArgs e)
        {
            if (English.Text.Trim() == "")
            {
                MessageBox.Show("Устгах үгийн англи нэрийг оруулна уу!");
                return;
            }

            try
            {
                string zam = Path.Combine(
                    AppContext.BaseDirectory, "words (1).db");

                using var holbolt = new SqliteConnection($"Data Source={zam}");
                holbolt.Open();

                string sql = "DELETE FROM words WHERE eng = @eng";

                using var command = new SqliteCommand(sql, holbolt);
                command.Parameters.AddWithValue("@eng", English.Text.Trim());

                int too = command.ExecuteNonQuery();

                if (too > 0)
                {
                    MessageBox.Show("Үг амжилттай устгагдлаа!");
                    English.Clear();
                    Монгол.Clear();
                    Russian.Clear();
                }
                else
                {
                    MessageBox.Show("Устгах үг олдсонгүй!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }

        private void hoosloh_Click(object sender, EventArgs e)
        {
            English.Clear();
            Монгол.Clear();
            Russian.Clear();
        }

        private void hadgalah_Click(object sender, EventArgs e)
        {
            if (English.Text.Trim() == "")
            {
                MessageBox.Show("Эхлээд хадгалах үгээ сонгоно уу!");
                return;
            }

            try
            {
                string zam = Path.Combine(
                    AppContext.BaseDirectory, "words (1).db");

                string savedZam = Path.Combine(
                    AppContext.BaseDirectory, "saved.db");

                using var holbolt = new SqliteConnection($"Data Source={zam}");
                holbolt.Open();

                using var command = holbolt.CreateCommand();

                command.CommandText = @"
        ATTACH DATABASE @saved AS sv;

        INSERT OR IGNORE INTO sv.saved_words
            (id, eng, mon, rus)
        SELECT id, eng, mon, rus
        FROM words
        WHERE eng = @eng;";

                command.Parameters.AddWithValue("@saved", savedZam);
                command.Parameters.AddWithValue("@eng", English.Text.Trim());

                int too = command.ExecuteNonQuery();

                MessageBox.Show("Хадгалах үйлдэл хийгдлээ!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа: " + ex.Message);
            }
        }
    }
}
