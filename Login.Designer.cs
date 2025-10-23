namespace SistemC
{
    partial class Login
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
            lblNome = new Label();
            lblSenha = new Label();
            panel1 = new Panel();
            btnSalvar = new Button();
            lblAlerta = new Label();
            txtSenha = new TextBox();
            txtUsuario = new TextBox();
            lblLogin = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI Symbol", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(32, 112);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(89, 25);
            lblNome.TabIndex = 0;
            lblNome.Text = "Usuario:";
            lblNome.Click += label1_Click;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI Symbol", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSenha.Location = new Point(44, 176);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(74, 25);
            lblSenha.TabIndex = 1;
            lblSenha.Text = "Senha:";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(btnSalvar);
            panel1.Controls.Add(lblAlerta);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(lblLogin);
            panel1.Controls.Add(lblSenha);
            panel1.Controls.Add(lblNome);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(437, 298);
            panel1.TabIndex = 2;
            // 
            // btnSalvar
            // 
            btnSalvar.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSalvar.Location = new Point(323, 222);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 35);
            btnSalvar.TabIndex = 6;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            // 
            // lblAlerta
            // 
            lblAlerta.AutoSize = true;
            lblAlerta.BackColor = Color.Yellow;
            lblAlerta.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlerta.ForeColor = Color.Red;
            lblAlerta.Location = new Point(44, 242);
            lblAlerta.Name = "lblAlerta";
            lblAlerta.Size = new Size(96, 15);
            lblAlerta.TabIndex = 5;
            lblAlerta.Text = "Usuário Inválido";
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(127, 173);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(271, 33);
            txtSenha.TabIndex = 4;
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(127, 109);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(271, 33);
            txtUsuario.TabIndex = 3;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Sitka Small", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogin.Location = new Point(163, 24);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(86, 31);
            lblLogin.TabIndex = 2;
            lblLogin.Text = "LOGIN";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 322);
            Controls.Add(panel1);
            Name = "Login";
            Text = "Login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblNome;
        private Label lblSenha;
        private Panel panel1;
        private TextBox txtUsuario;
        private Label lblLogin;
        private Button btnSalvar;
        private Label lblAlerta;
        private TextBox txtSenha;
    }
}