using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Npgsql;

namespace AgendamentoSalas
{
    public partial class Form2 : Form
    {
        string connection = "Host=localhost;Port=5432;Database=AgendamentoSalas;Username=postgres;Password=0m9n8b7v";
        public Form2()
        {
            InitializeComponent();
            CarregarSalas();
        }

        private void CarregarSalas()
        {
            cbSala.Items.Clear();

            using var conn = new NpgsqlConnection(connection);
            conn.Open();

            string sql = "SELECT * FROM sala";

            using var cmd = new NpgsqlCommand(sql, conn);
            using var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                cbSala.Items.Add(new { Id = rd["id"], Nome = rd["nome"] });
            }
            cbSala.DisplayMember = "Nome";
            cbSala.ValueMember = "Id";
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            dynamic sala = cbSala.SelectedItem;
            if (sala == null)
            {
                MessageBox.Show("Selecione uma sala para agendar.");
                return;
            }

            using var conn = new NpgsqlConnection(connection);
            conn.Open();

            string sql = "INSERT INTO agendamento (sala_id, data_inicio, data_fim) VALUES (@sala_id, @inicio, @fim)";

            using var cmd = new NpgsqlCommand(sql, conn);

            DateTime inicio = dtInicio.Value;
            DateTime fim = dtFim.Value;

            inicio = new DateTime(inicio.Year, inicio.Month, inicio.Day, inicio.Hour, inicio.Minute, 0);
            fim = new DateTime(fim.Year, fim.Month, fim.Day, fim.Hour, fim.Minute, 0);

            cmd.Parameters.AddWithValue("@sala_id", sala.Id);
            cmd.Parameters.AddWithValue("@inicio", inicio);
            cmd.Parameters.AddWithValue("@fim", fim);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Agendamento realizado com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao realizar agendamento: " + ex.Message);
            }
        }
    }
}
