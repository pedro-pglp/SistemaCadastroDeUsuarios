namespace SistemC
{
    partial class Sobre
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
            panel1 = new Panel();
            lblVersaoSistema = new Label();
            lblDireitos = new Label();
            lblDesenvolvedores = new Label();
            lblNomeSistema = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(lblVersaoSistema);
            panel1.Controls.Add(lblDireitos);
            panel1.Controls.Add(lblDesenvolvedores);
            panel1.Controls.Add(lblNomeSistema);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(671, 229);
            panel1.TabIndex = 0;
            // 
            // lblVersaoSistema
            // 
            lblVersaoSistema.AutoSize = true;
            lblVersaoSistema.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVersaoSistema.Location = new Point(278, 51);
            lblVersaoSistema.Name = "lblVersaoSistema";
            lblVersaoSistema.Size = new Size(117, 25);
            lblVersaoSistema.TabIndex = 3;
            lblVersaoSistema.Text = "Versão - 1.0";
            // 
            // lblDireitos
            // 
            lblDireitos.AutoSize = true;
            lblDireitos.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDireitos.Location = new Point(168, 164);
            lblDireitos.Name = "lblDireitos";
            lblDireitos.Size = new Size(348, 25);
            lblDireitos.TabIndex = 2;
            lblDireitos.Text = "© 2025 - Todos os direitos reservados";
            // 
            // lblDesenvolvedores
            // 
            lblDesenvolvedores.AutoSize = true;
            lblDesenvolvedores.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDesenvolvedores.Location = new Point(3, 108);
            lblDesenvolvedores.Name = "lblDesenvolvedores";
            lblDesenvolvedores.Size = new Size(658, 25);
            lblDesenvolvedores.TabIndex = 1;
            lblDesenvolvedores.Text = "Desenvolvido por Pedro Gonçalves Lopes Pinherio e Heitor Mendes Lima";
            // 
            // lblNomeSistema
            // 
            lblNomeSistema.AutoSize = true;
            lblNomeSistema.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeSistema.Location = new Point(195, 0);
            lblNomeSistema.Name = "lblNomeSistema";
            lblNomeSistema.Size = new Size(300, 25);
            lblNomeSistema.TabIndex = 0;
            lblNomeSistema.Text = "Sistema de Cadastro de Usuários";
            lblNomeSistema.Click += lblNomeSistema_Click;
            // 
            // Sobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(695, 253);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Sobre";
            Text = "Sobre";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblVersaoSistema;
        private Label lblDireitos;
        private Label lblDesenvolvedores;
        private Label lblNomeSistema;
    }
}