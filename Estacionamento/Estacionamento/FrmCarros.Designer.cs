namespace Estacionamento
{
    partial class FrmCarros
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtModelo = new TextBox();
            TxtPlaca = new TextBox();
            txtCor = new TextBox();
            btnCadastrar = new Button();
            label = new Label();
            Foto = new PictureBox();
            lbl = new Label();
            lblFoto = new Label();
            btnFoto = new Button();
            label4 = new Label();
            cmbVagas = new ComboBox();
            lblHora = new Label();
            timerHora = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)Foto).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 69);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Modelo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(85, 149);
            label3.Name = "label3";
            label3.Size = new Size(32, 20);
            label3.TabIndex = 2;
            label3.Text = "Cor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(73, 108);
            label2.Name = "label2";
            label2.Size = new Size(44, 20);
            label2.TabIndex = 4;
            label2.Text = "Placa";
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(151, 66);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(125, 27);
            txtModelo.TabIndex = 5;
            // 
            // TxtPlaca
            // 
            TxtPlaca.Location = new Point(151, 105);
            TxtPlaca.Name = "TxtPlaca";
            TxtPlaca.Size = new Size(125, 27);
            TxtPlaca.TabIndex = 6;
            // 
            // txtCor
            // 
            txtCor.Location = new Point(151, 146);
            txtCor.Name = "txtCor";
            txtCor.Size = new Size(125, 27);
            txtCor.TabIndex = 7;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(73, 322);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(182, 29);
            btnCadastrar.TabIndex = 11;
            btnCadastrar.Text = "Cadastrar veiculo";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(76, 244);
            label.Name = "label";
            label.Size = new Size(46, 20);
            label.TabIndex = 12;
            label.Text = "Hora ";
            // 
            // Foto
            // 
            Foto.Location = new Point(396, 75);
            Foto.Name = "Foto";
            Foto.Size = new Size(236, 158);
            Foto.TabIndex = 13;
            Foto.TabStop = false;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Location = new Point(396, 40);
            lbl.Name = "lbl";
            lbl.Size = new Size(39, 20);
            lbl.TabIndex = 14;
            lbl.Text = "Foto";
            lbl.Click += lbl_Click;
            // 
            // lblFoto
            // 
            lblFoto.AutoSize = true;
            lblFoto.Location = new Point(459, 261);
            lblFoto.Name = "lblFoto";
            lblFoto.Size = new Size(121, 20);
            lblFoto.TabIndex = 15;
            lblFoto.Text = "Caminho da foto";
            // 
            // btnFoto
            // 
            btnFoto.Location = new Point(517, 36);
            btnFoto.Name = "btnFoto";
            btnFoto.Size = new Size(94, 29);
            btnFoto.TabIndex = 16;
            btnFoto.Text = "Adicionar";
            btnFoto.UseVisualStyleBackColor = true;
            btnFoto.Click += btnFoto_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(76, 189);
            label4.Name = "label4";
            label4.Size = new Size(42, 20);
            label4.TabIndex = 18;
            label4.Text = "Vaga";
            // 
            // cmbVagas
            // 
            cmbVagas.FormattingEnabled = true;
            cmbVagas.Location = new Point(151, 189);
            cmbVagas.Name = "cmbVagas";
            cmbVagas.Size = new Size(151, 28);
            cmbVagas.TabIndex = 19;
            cmbVagas.SelectedIndexChanged += cmbVagas_SelectedIndexChanged;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(153, 247);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(50, 20);
            lblHora.TabIndex = 20;
            lblHora.Text = "label5";
            lblHora.Click += lblEntrada_Click;
            // 
            // timerHora
            // 
            timerHora.Tick += timerHora_Tick;
            // 
            // FrmCarros
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 450);
            Controls.Add(lblHora);
            Controls.Add(cmbVagas);
            Controls.Add(label4);
            Controls.Add(btnFoto);
            Controls.Add(lblFoto);
            Controls.Add(lbl);
            Controls.Add(Foto);
            Controls.Add(label);
            Controls.Add(btnCadastrar);
            Controls.Add(txtCor);
            Controls.Add(TxtPlaca);
            Controls.Add(txtModelo);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "FrmCarros";
            Text = "FrmCarros";
            Load += FrmCarros_Load;
            ((System.ComponentModel.ISupportInitialize)Foto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label3;
        private Label label2;
        private TextBox txtModelo;
        private TextBox TxtPlaca;
        private TextBox txtCor;
        private Button btnCadastrar;
        private Label label;
        private PictureBox Foto;
        private Label lbl;
        private Label lblFoto;
        private Button btnFoto;
        private Label label4;
        private ComboBox cmbVagas;
        private Label lblHora;
        private System.Windows.Forms.Timer timerHora;
    }
}