namespace AgendamentoSalas
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cbSala = new ComboBox();
            dtInicio = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            dtFim = new DateTimePicker();
            btnSalvar = new Button();
            SuspendLayout();
            // 
            // cbSala
            // 
            cbSala.FormattingEnabled = true;
            cbSala.Location = new Point(12, 35);
            cbSala.Name = "cbSala";
            cbSala.Size = new Size(121, 23);
            cbSala.TabIndex = 0;
            // 
            // dtInicio
            // 
            dtInicio.CustomFormat = "dd/MM/yyyy   HH:mm";
            dtInicio.Format = DateTimePickerFormat.Custom;
            dtInicio.Location = new Point(12, 99);
            dtInicio.Name = "dtInicio";
            dtInicio.ShowUpDown = true;
            dtInicio.Size = new Size(121, 23);
            dtInicio.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 17);
            label1.Name = "label1";
            label1.Size = new Size(82, 15);
            label1.TabIndex = 2;
            label1.Text = "Escolha a sala:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 81);
            label2.Name = "label2";
            label2.Size = new Size(176, 15);
            label2.TabIndex = 3;
            label2.Text = "Selecione a data e hora de início";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 146);
            label3.Name = "label3";
            label3.Size = new Size(165, 15);
            label3.TabIndex = 4;
            label3.Text = "Selecione a data e hora de fim";
            // 
            // dtFim
            // 
            dtFim.CustomFormat = "dd/MM/yyyy    HH:mm";
            dtFim.Format = DateTimePickerFormat.Custom;
            dtFim.Location = new Point(12, 164);
            dtFim.Name = "dtFim";
            dtFim.ShowUpDown = true;
            dtFim.Size = new Size(121, 23);
            dtFim.TabIndex = 5;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(12, 215);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 23);
            btnSalvar.TabIndex = 6;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalvar);
            Controls.Add(dtFim);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtInicio);
            Controls.Add(cbSala);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbSala;
        private DateTimePicker dtInicio;
        private Label label1;
        private Label label2;
        private Label label3;
        private DateTimePicker dtFim;
        private Button btnSalvar;
    }
}