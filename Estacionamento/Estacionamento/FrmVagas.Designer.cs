namespace Estacionamento
{
    partial class FrmVagas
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
            label1 = new Label();
            txtVaga = new TextBox();
            btnCadastar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 83);
            label1.Name = "label1";
            label1.Size = new Size(120, 20);
            label1.TabIndex = 0;
            label1.Text = "Numero da vaga";
            // 
            // txtVaga
            // 
            txtVaga.Location = new Point(201, 80);
            txtVaga.Name = "txtVaga";
            txtVaga.Size = new Size(125, 27);
            txtVaga.TabIndex = 1;
            // 
            // btnCadastar
            // 
            btnCadastar.Location = new Point(130, 155);
            btnCadastar.Name = "btnCadastar";
            btnCadastar.Size = new Size(131, 29);
            btnCadastar.TabIndex = 2;
            btnCadastar.Text = "Cadastrar vaga";
            btnCadastar.UseVisualStyleBackColor = true;
            btnCadastar.Click += btnCadastar_Click;
            // 
            // FrmVagas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCadastar);
            Controls.Add(txtVaga);
            Controls.Add(label1);
            Name = "FrmVagas";
            Text = "FrmVagas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtVaga;
        private Button btnCadastar;
    }
}