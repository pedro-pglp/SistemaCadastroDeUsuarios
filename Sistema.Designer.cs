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
            sairToolStripMenuItem = new ToolStripMenuItem();
            mnucadastro = new ToolStripMenuItem();
            mnuUsuarioCredencial = new ToolStripMenuItem();
            mnuCadastroAdmin = new ToolStripMenuItem();
            mnuRelatorio = new ToolStripMenuItem();
            mnuUsuariosRelatorip = new ToolStripMenuItem();
            mnuAjuda = new ToolStripMenuItem();
            mnuSobreAjuda = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuarquivo, mnucadastro, mnuRelatorio, mnuAjuda });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuarquivo
            // 
            mnuarquivo.DropDownItems.AddRange(new ToolStripItem[] { sairToolStripMenuItem });
            mnuarquivo.Name = "mnuarquivo";
            mnuarquivo.Size = new Size(61, 20);
            mnuarquivo.Text = "&Arquivo";
            mnuarquivo.Click += arquivoToolStripMenuItem_Click;
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.RightToLeftAutoMirrorImage = true;
            sairToolStripMenuItem.Size = new Size(93, 22);
            sairToolStripMenuItem.Text = "&Sair";
            sairToolStripMenuItem.Click += mnuArquivoSair_Click;
            // 
            // mnucadastro
            // 
            mnucadastro.DropDownItems.AddRange(new ToolStripItem[] { mnuUsuarioCredencial, mnuCadastroAdmin });
            mnucadastro.Name = "mnucadastro";
            mnucadastro.Size = new Size(72, 20);
            mnucadastro.Text = "&Cadasatro";
            // 
            // mnuUsuarioCredencial
            // 
            mnuUsuarioCredencial.Name = "mnuUsuarioCredencial";
            mnuUsuarioCredencial.Size = new Size(114, 22);
            mnuUsuarioCredencial.Text = "&Usuário";
            // 
            // mnuCadastroAdmin
            // 
            mnuCadastroAdmin.Name = "mnuCadastroAdmin";
            mnuCadastroAdmin.Size = new Size(114, 22);
            mnuCadastroAdmin.Text = "&ADMIN";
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
            mnuUsuariosRelatorip.Size = new Size(119, 22);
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
            mnuSobreAjuda.Size = new Size(104, 22);
            mnuSobreAjuda.Text = "&Sobre";
            // 
            // Sistema
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Sistema";
            Text = "Sistema";
            FormClosing += Sistema_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuarquivo;
        private ToolStripMenuItem sairToolStripMenuItem;
        private ToolStripMenuItem mnucadastro;
        private ToolStripMenuItem mnuRelatorio;
        private ToolStripMenuItem mnuUsuariosRelatorip;
        private ToolStripMenuItem mnuAjuda;
        private ToolStripMenuItem mnuSobreAjuda;
        private ToolStripMenuItem mnuUsuarioCredencial;
        private ToolStripMenuItem mnuCadastroAdmin;
    }
}