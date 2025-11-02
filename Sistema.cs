using System;
using System.Runtime.CompilerServices;

namespace SistemC
{
    public partial class Sistema : Form
    {
        private static Sistema? _instance;

        private static Credencial? _credencial;

        private Sistema(Usuario usuario)
        {
            InitializeComponent();

            Text = "Sistema [v0/1] / " + usuario.Nome;
            mnuCadastro.Enabled = usuario.Credencial.Gerente;


            _credencial = UsuarioRepository.FindByIdWCredencial(usuario.Id)?.Credencial;

            if (usuario.Credencial.UltimoAcesso == new DateTime(0001, 01, 01, 00, 00, 00))
                staBarraUltimoAcesso.Visible = false;

            _credencial = UsuarioRepository.FindByIdWCredencial(usuario.Id)?.Credencial;

            staBarraUltimoAcesso.Text = $"Último Acesso: {_credencial.UltimoAcesso}";
        }

        public static Sistema GetInstance(Usuario usuario)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new Sistema(usuario);
            }
            return _instance;

        }
        private void arquivoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void relatórioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Relatorio listajanela = Relatorio.GetInstance();
            listajanela.MdiParent = this;
            listajanela.BringToFront();
            listajanela.WindowState = FormWindowState.Normal;
            listajanela.Show();
        }

        private void mnuArquivoSair_Click(object sender, EventArgs e)
        {
            Close();
            Login.GetInstance();
        }

        private void Sistema_FormClosing(object sender, FormClosingEventArgs e)
        {
            Login.GetInstance().Show();
            _credencial.UltimoAcesso = DateTime.Now;
            CredencialRepository.SaveOrUpdate(_credencial);
        }

        private void Sistema_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void m(object sender, EventArgs e)
        {

        }

        private void mnuCadastroclick(object sender, EventArgs e)
        {

        }

        private void mnuCadastroUsuarioClick(object sender, EventArgs e)
        {
            CadastroUsuario cadastroUsuarioForm = CadastroUsuario.GetInstance();
            cadastroUsuarioForm.MdiParent = this;
            cadastroUsuarioForm.BringToFront();
            cadastroUsuarioForm.WindowState = FormWindowState.Normal;
            cadastroUsuarioForm.Show();
        }

        private void mnuCadastro_Click(object sender, EventArgs e)
        {

        }

        private void mnuSobreAjuda_Click(object sender, EventArgs e)
        {
            Sobre sobre = Sobre.GetInstance();
            sobre.MdiParent = this;
            sobre.BringToFront();
            sobre.WindowState = FormWindowState.Normal;
            sobre.Show();
        }
    }
}
