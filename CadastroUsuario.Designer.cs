namespace SistemC
{
    partial class CadastroUsuario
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
            pnlCadastroUsuario = new Panel();
            lblAlertaEmaiExiste = new Label();
            lblAlertaUsuarioExiste = new Label();
            lblAlertaCampos = new Label();
            lblAlertaSalvo = new Label();
            btnSalvarCadastro = new Button();
            chkGerenteCadastro = new CheckBox();
            mskTelefoneCadastro = new MaskedTextBox();
            txtSenhaCadastro = new TextBox();
            txtUsuarioCadastro = new TextBox();
            txtEmailCadastro = new TextBox();
            txtNomeCadastro = new TextBox();
            lblSenhaCadastro = new Label();
            lblUsuarioCadastro = new Label();
            lblTelefoneCadastro = new Label();
            lblEmailCadastro = new Label();
            lblNomeCadastro = new Label();
            pnlCadastroUsuario.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCadastroUsuario
            // 
            pnlCadastroUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCadastroUsuario.Controls.Add(lblAlertaSalvo);
            pnlCadastroUsuario.Controls.Add(lblAlertaEmaiExiste);
            pnlCadastroUsuario.Controls.Add(lblAlertaUsuarioExiste);
            pnlCadastroUsuario.Controls.Add(lblAlertaCampos);
            pnlCadastroUsuario.Controls.Add(btnSalvarCadastro);
            pnlCadastroUsuario.Controls.Add(chkGerenteCadastro);
            pnlCadastroUsuario.Controls.Add(mskTelefoneCadastro);
            pnlCadastroUsuario.Controls.Add(txtSenhaCadastro);
            pnlCadastroUsuario.Controls.Add(txtUsuarioCadastro);
            pnlCadastroUsuario.Controls.Add(txtEmailCadastro);
            pnlCadastroUsuario.Controls.Add(txtNomeCadastro);
            pnlCadastroUsuario.Controls.Add(lblSenhaCadastro);
            pnlCadastroUsuario.Controls.Add(lblUsuarioCadastro);
            pnlCadastroUsuario.Controls.Add(lblTelefoneCadastro);
            pnlCadastroUsuario.Controls.Add(lblEmailCadastro);
            pnlCadastroUsuario.Controls.Add(lblNomeCadastro);
            pnlCadastroUsuario.Location = new Point(12, 12);
            pnlCadastroUsuario.Name = "pnlCadastroUsuario";
            pnlCadastroUsuario.Size = new Size(360, 322);
            pnlCadastroUsuario.TabIndex = 0;
            // 
            // lblAlertaEmaiExiste
            // 
            lblAlertaEmaiExiste.AutoSize = true;
            lblAlertaEmaiExiste.BackColor = Color.Yellow;
            lblAlertaEmaiExiste.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlertaEmaiExiste.ForeColor = Color.Red;
            lblAlertaEmaiExiste.Location = new Point(13, 297);
            lblAlertaEmaiExiste.Name = "lblAlertaEmaiExiste";
            lblAlertaEmaiExiste.Size = new Size(189, 16);
            lblAlertaEmaiExiste.TabIndex = 16;
            lblAlertaEmaiExiste.Text = "Este email já está em uso.";
            lblAlertaEmaiExiste.Visible = false;
            // 
            // lblAlertaUsuarioExiste
            // 
            lblAlertaUsuarioExiste.AutoSize = true;
            lblAlertaUsuarioExiste.BackColor = Color.Yellow;
            lblAlertaUsuarioExiste.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlertaUsuarioExiste.ForeColor = Color.Red;
            lblAlertaUsuarioExiste.Location = new Point(20, 297);
            lblAlertaUsuarioExiste.Name = "lblAlertaUsuarioExiste";
            lblAlertaUsuarioExiste.Size = new Size(249, 16);
            lblAlertaUsuarioExiste.TabIndex = 14;
            lblAlertaUsuarioExiste.Text = "Este nome de usuário está em uso.";
            lblAlertaUsuarioExiste.Visible = false;
            // 
            // lblAlertaCampos
            // 
            lblAlertaCampos.AutoSize = true;
            lblAlertaCampos.BackColor = Color.Yellow;
            lblAlertaCampos.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlertaCampos.ForeColor = Color.Red;
            lblAlertaCampos.Location = new Point(13, 297);
            lblAlertaCampos.Name = "lblAlertaCampos";
            lblAlertaCampos.Size = new Size(256, 16);
            lblAlertaCampos.TabIndex = 13;
            lblAlertaCampos.Text = "Os campos devem ser preenchidos.";
            lblAlertaCampos.Visible = false;
            // 
            // lblAlertaSalvo
            // 
            lblAlertaSalvo.AutoSize = true;
            lblAlertaSalvo.BackColor = Color.Silver;
            lblAlertaSalvo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlertaSalvo.ForeColor = Color.Green;
            lblAlertaSalvo.Location = new Point(13, 293);
            lblAlertaSalvo.Name = "lblAlertaSalvo";
            lblAlertaSalvo.Size = new Size(151, 20);
            lblAlertaSalvo.TabIndex = 12;
            lblAlertaSalvo.Text = "Usuário Cadastrado!";
            lblAlertaSalvo.Visible = false;
            lblAlertaSalvo.Click += lblAlertaSalvo_Click;
            // 
            // btnSalvarCadastro
            // 
            btnSalvarCadastro.Location = new Point(272, 250);
            btnSalvarCadastro.Name = "btnSalvarCadastro";
            btnSalvarCadastro.Size = new Size(75, 23);
            btnSalvarCadastro.TabIndex = 11;
            btnSalvarCadastro.Text = "Salvar";
            btnSalvarCadastro.UseVisualStyleBackColor = true;
            btnSalvarCadastro.Click += btnSalvarCadastro_Click;
            // 
            // chkGerenteCadastro
            // 
            chkGerenteCadastro.AutoSize = true;
            chkGerenteCadastro.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            chkGerenteCadastro.Location = new Point(102, 245);
            chkGerenteCadastro.Name = "chkGerenteCadastro";
            chkGerenteCadastro.Size = new Size(99, 29);
            chkGerenteCadastro.TabIndex = 10;
            chkGerenteCadastro.Text = "Gerente";
            chkGerenteCadastro.UseVisualStyleBackColor = true;
            chkGerenteCadastro.CheckedChanged += chkGerenteCadastro_CheckedChanged;
            // 
            // mskTelefoneCadastro
            // 
            mskTelefoneCadastro.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mskTelefoneCadastro.Location = new Point(102, 128);
            mskTelefoneCadastro.Mask = "(00) 00000-0000";
            mskTelefoneCadastro.Name = "mskTelefoneCadastro";
            mskTelefoneCadastro.Size = new Size(119, 29);
            mskTelefoneCadastro.TabIndex = 9;
            mskTelefoneCadastro.MaskInputRejected += mskTelefoneCadastro_MaskInputRejected;
            mskTelefoneCadastro.KeyUp += mskTelefoneCadastro_KeyUp;
            // 
            // txtSenhaCadastro
            // 
            txtSenhaCadastro.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenhaCadastro.Location = new Point(102, 210);
            txtSenhaCadastro.Name = "txtSenhaCadastro";
            txtSenhaCadastro.PasswordChar = '•';
            txtSenhaCadastro.Size = new Size(197, 29);
            txtSenhaCadastro.TabIndex = 8;
            txtSenhaCadastro.TextChanged += txtSenhaCadastro_TextChanged;
            txtSenhaCadastro.KeyUp += txtSenhaCadastro_KeyUp;
            // 
            // txtUsuarioCadastro
            // 
            txtUsuarioCadastro.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuarioCadastro.Location = new Point(102, 171);
            txtUsuarioCadastro.Name = "txtUsuarioCadastro";
            txtUsuarioCadastro.Size = new Size(197, 29);
            txtUsuarioCadastro.TabIndex = 7;
            txtUsuarioCadastro.TextChanged += txtUsuarioCadastro_TextChanged;
            txtUsuarioCadastro.KeyUp += txtUsuarioCadastro_KeyUp;
            // 
            // txtEmailCadastro
            // 
            txtEmailCadastro.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmailCadastro.Location = new Point(102, 87);
            txtEmailCadastro.Name = "txtEmailCadastro";
            txtEmailCadastro.Size = new Size(197, 29);
            txtEmailCadastro.TabIndex = 6;
            txtEmailCadastro.TextChanged += txtEmailCadastro_TextChanged;
            txtEmailCadastro.KeyUp += txtEmailCadastro_KeyUp;
            // 
            // txtNomeCadastro
            // 
            txtNomeCadastro.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNomeCadastro.Location = new Point(102, 45);
            txtNomeCadastro.Name = "txtNomeCadastro";
            txtNomeCadastro.Size = new Size(197, 29);
            txtNomeCadastro.TabIndex = 5;
            txtNomeCadastro.TextChanged += txtNomeCadastro_TextChanged;
            txtNomeCadastro.KeyUp += txtNomeCadastro_KeyUp;
            // 
            // lblSenhaCadastro
            // 
            lblSenhaCadastro.AutoSize = true;
            lblSenhaCadastro.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSenhaCadastro.Location = new Point(26, 210);
            lblSenhaCadastro.Name = "lblSenhaCadastro";
            lblSenhaCadastro.Size = new Size(70, 25);
            lblSenhaCadastro.TabIndex = 4;
            lblSenhaCadastro.Text = "Senha:";
            // 
            // lblUsuarioCadastro
            // 
            lblUsuarioCadastro.AutoSize = true;
            lblUsuarioCadastro.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblUsuarioCadastro.Location = new Point(13, 171);
            lblUsuarioCadastro.Name = "lblUsuarioCadastro";
            lblUsuarioCadastro.Size = new Size(83, 25);
            lblUsuarioCadastro.TabIndex = 3;
            lblUsuarioCadastro.Text = "Usuario:";
            // 
            // lblTelefoneCadastro
            // 
            lblTelefoneCadastro.AutoSize = true;
            lblTelefoneCadastro.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTelefoneCadastro.Location = new Point(5, 128);
            lblTelefoneCadastro.Name = "lblTelefoneCadastro";
            lblTelefoneCadastro.Size = new Size(91, 25);
            lblTelefoneCadastro.TabIndex = 2;
            lblTelefoneCadastro.Text = "Telefone:";
            // 
            // lblEmailCadastro
            // 
            lblEmailCadastro.AutoSize = true;
            lblEmailCadastro.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblEmailCadastro.Location = new Point(31, 87);
            lblEmailCadastro.Name = "lblEmailCadastro";
            lblEmailCadastro.Size = new Size(65, 25);
            lblEmailCadastro.TabIndex = 1;
            lblEmailCadastro.Text = "Email:";
            // 
            // lblNomeCadastro
            // 
            lblNomeCadastro.AutoSize = true;
            lblNomeCadastro.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNomeCadastro.Location = new Point(26, 45);
            lblNomeCadastro.Name = "lblNomeCadastro";
            lblNomeCadastro.Size = new Size(70, 25);
            lblNomeCadastro.TabIndex = 0;
            lblNomeCadastro.Text = "Nome:";
            // 
            // CadastroUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 346);
            Controls.Add(pnlCadastroUsuario);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "CadastroUsuario";
            Text = "CadastroUsuario";
            pnlCadastroUsuario.ResumeLayout(false);
            pnlCadastroUsuario.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCadastroUsuario;
        private Label lblSenhaCadastro;
        private Label lblUsuarioCadastro;
        private Label lblTelefoneCadastro;
        private Label lblEmailCadastro;
        private Label lblNomeCadastro;
        private MaskedTextBox mskTelefoneCadastro;
        private TextBox txtSenhaCadastro;
        private TextBox txtUsuarioCadastro;
        private TextBox txtEmailCadastro;
        private TextBox txtNomeCadastro;
        private CheckBox chkGerenteCadastro;
        private Button btnSalvarCadastro;
        private Label lblAlertaSalvo;
        private Label lblAlertaCampos;
        private Label lblAlertaUsuarioExiste;
        private Label lblAlertaEmaiExiste;
    }
}