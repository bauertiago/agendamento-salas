namespace AgendamentoSalas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNome = new TextBox();
            btnSalvar = new Button();
            btnListar = new Button();
            listSala = new ListBox();
            btnDeletar = new Button();
            btnAgendamento = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(80, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome da Sala";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(12, 27);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(156, 23);
            txtNome.TabIndex = 1;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(12, 69);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 23);
            btnSalvar.TabIndex = 2;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(93, 69);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(75, 23);
            btnListar.TabIndex = 3;
            btnListar.Text = "Listar";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // listSala
            // 
            listSala.FormattingEnabled = true;
            listSala.Location = new Point(12, 111);
            listSala.Name = "listSala";
            listSala.Size = new Size(156, 79);
            listSala.TabIndex = 4;
            // 
            // btnDeletar
            // 
            btnDeletar.Location = new Point(12, 200);
            btnDeletar.Name = "btnDeletar";
            btnDeletar.Size = new Size(75, 23);
            btnDeletar.TabIndex = 5;
            btnDeletar.Text = "Deletar";
            btnDeletar.UseVisualStyleBackColor = true;
            btnDeletar.Click += btnDeletar_Click;
            // 
            // btnAgendamento
            // 
            btnAgendamento.Location = new Point(12, 229);
            btnAgendamento.Name = "btnAgendamento";
            btnAgendamento.Size = new Size(156, 23);
            btnAgendamento.TabIndex = 6;
            btnAgendamento.Text = "Ir para Agendamentos";
            btnAgendamento.UseVisualStyleBackColor = true;
            btnAgendamento.Click += btnAgendamento_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAgendamento);
            Controls.Add(btnDeletar);
            Controls.Add(listSala);
            Controls.Add(btnListar);
            Controls.Add(btnSalvar);
            Controls.Add(txtNome);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNome;
        private Button btnSalvar;
        private Button btnListar;
        private ListBox listSala;
        private Button btnDeletar;
        private Button btnAgendamento;
    }
}
