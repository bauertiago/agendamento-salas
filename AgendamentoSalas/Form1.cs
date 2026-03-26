using Npgsql;
namespace AgendamentoSalas
{
    public partial class Form1 : Form
    {
        string connection = "Host=localhost;Port=5432;Database=AgendamentoSalas;Username=postgres;Password=0m9n8b7v";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();

            if (string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("O nome da sala não pode ser vazio.");
                return;
            }

            using var conn = new NpgsqlConnection(connection);
            conn.Open();

            string sql = "INSERT INTO sala (nome) VALUES (@nome)";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", nome);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sala cadastrada com sucesso!");

                txtNome.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar sala: " + ex.Message);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            listSala.Items.Clear();

            using var conn = new NpgsqlConnection(connection);
            conn.Open();

            string sql = "SELECT * FROM sala";

            using var cmd = new NpgsqlCommand(sql, conn);
            using var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                listSala.Items.Add(rd["id"] + " - " + rd["nome"].ToString());
            }
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            if (listSala.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma sala para deletar.");
                return;
            }

            string selecaoSala = listSala.SelectedItem.ToString();
            int id = int.Parse(selecaoSala.Split('-')[0].Trim());

            using var conn = new NpgsqlConnection(connection);
            conn.Open();

            string sql = "DELETE FROM sala WHERE id = @id";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sala deletada com sucesso!");
                btnListar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao deletar sala: " + ex.Message);
            }

        }

        private void btnAgendamento_Click(object sender, EventArgs e)
        {
            Form2 tela = new Form2();
            tela.ShowDialog();
        }
    }
}
