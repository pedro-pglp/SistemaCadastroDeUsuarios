namespace SistemC
{
    partial class Sistema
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
            menuStrip1 = new MenuStrip();
            mnuarquivo = new ToolStripMenuItem();
            mnuSairAquivo = new ToolStripMenuItem();
            mnuCadastro = new ToolStripMenuItem();
            mnuUsuarioCredencial = new ToolStripMenuItem();
            mnuRelatorio = new ToolStripMenuItem();
            mnuUsuariosRelatorip = new ToolStripMenuItem();
            mnuAjuda = new ToolStripMenuItem();
            mnuSobreAjuda = new ToolStripMenuItem();
            staUltimoAcesso = new StatusStrip();
            staBarraUltimoAcesso = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            staUltimoAcesso.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuarquivo, mnuCadastro, mnuRelatorio, mnuAjuda });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(799, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuarquivo
            // 
            mnuarquivo.DropDownItems.AddRange(new ToolStripItem[] { mnuSairAquivo });
            mnuarquivo.Name = "mnuarquivo";
            mnuarquivo.Size = new Size(61, 20);
            mnuarquivo.Text = "&Arquivo";
            mnuarquivo.Click += arquivoToolStripMenuItem_Click;
            // 
            // mnuSairAquivo
            // 
            mnuSairAquivo.Name = "mnuSairAquivo";
            mnuSairAquivo.RightToLeftAutoMirrorImage = true;
            mnuSairAquivo.Size = new Size(93, 22);
            mnuSairAquivo.Text = "&Sair";
            mnuSairAquivo.Click += mnuArquivoSair_Click;
            // 
            // mnuCadastro
            // 
            mnuCadastro.DropDownItems.AddRange(new ToolStripItem[] { mnuUsuarioCredencial });
            mnuCadastro.Name = "mnuCadastro";
            mnuCadastro.Size = new Size(66, 20);
            mnuCadastro.Text = "&Cadastro";
            mnuCadastro.Click += mnuCadastro_Click;
            // 
            // mnuUsuarioCredencial
            // 
            mnuUsuarioCredencial.Name = "mnuUsuarioCredencial";
            mnuUsuarioCredencial.Size = new Size(114, 22);
            mnuUsuarioCredencial.Text = "&Usuário";
            mnuUsuarioCredencial.Click += mnuCadastroUsuarioClick;
            // 
            // mnuRelatorio
            // 
            mnuRelatorio.DropDownItems.AddRange(new ToolStripItem[] { mnuUsuariosRelatorip });
            mnuRelatorio.Name = "mnuRelatorio";
            mnuRelatorio.Size = new Size(66, 20);
            mnuRelatorio.Text = "&Relatorio";
            // 
            // mnuUsuariosRelatorip
            // 
            mnuUsuariosRelatorip.Name = "mnuUsuariosRelatorip";
            mnuUsuariosRelatorip.Size = new Size(180, 22);
            mnuUsuariosRelatorip.Text = "&Usuários";
            mnuUsuariosRelatorip.Click += relatórioToolStripMenuItem_Click;
            // 
            // mnuAjuda
            // 
            mnuAjuda.DropDownItems.AddRange(new ToolStripItem[] { mnuSobreAjuda });
            mnuAjuda.Name = "mnuAjuda";
            mnuAjuda.Size = new Size(50, 20);
            mnuAjuda.Text = "&Ajuda";
            // 
            // mnuSobreAjuda
            // 
            mnuSobreAjuda.Name = "mnuSobreAjuda";
            mnuSobreAjuda.Size = new Size(180, 22);
            mnuSobreAjuda.Text = "&Sobre";
            mnuSobreAjuda.Click += mnuSobreAjuda_Click;
            // 
            // staUltimoAcesso
            // 
            staUltimoAcesso.Items.AddRange(new ToolStripItem[] { staBarraUltimoAcesso });
            staUltimoAcesso.Location = new Point(0, 374);
            staUltimoAcesso.Name = "staUltimoAcesso";
            staUltimoAcesso.Size = new Size(799, 22);
            staUltimoAcesso.TabIndex = 2;
            staUltimoAcesso.Text = "statusStrip1";
            // 
            // staBarraUltimoAcesso
            // 
            staBarraUltimoAcesso.Name = "staBarraUltimoAcesso";
            staBarraUltimoAcesso.Size = new Size(86, 17);
            staBarraUltimoAcesso.Text = "Último Acesso:";
            // 
            // Sistema
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(799, 396);
            Controls.Add(staUltimoAcesso);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Sistema";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema";
            WindowState = FormWindowState.Maximized;
            FormClosing += Sistema_FormClosing;
            FormClosed += Sistema_FormClosed;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            staUltimoAcesso.ResumeLayout(false);
            staUltimoAcesso.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuarquivo;
        private ToolStripMenuItem mnuSairAquivo;
        private ToolStripMenuItem mnuRelatorio;
        private ToolStripMenuItem mnuUsuariosRelatorip;
        private ToolStripMenuItem mnuAjuda;
        private ToolStripMenuItem mnuSobreAjuda;
        private ToolStripMenuItem mnuUsuarioCredencial;
        private StatusStrip staUltimoAcesso;
        private ToolStripMenuItem mnuCadastro;
        private ToolStripStatusLabel staBarraUltimoAcesso;
    }
}