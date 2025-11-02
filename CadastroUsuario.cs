using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemC
{
    public partial class CadastroUsuario : Form
    {
        private static CadastroUsuario? _instance;
        public CadastroUsuario()
        {
            InitializeComponent();
        }

        public static CadastroUsuario? GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
                _instance = new CadastroUsuario();

            return _instance;
        }

        private void txtNomeCadastro_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmailCadastro.Focus();
                txtEmailCadastro.SelectAll();
            }
        }

        private void txtEmailCadastro_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                mskTelefoneCadastro.Focus();
                mskTelefoneCadastro.SelectAll();
            }
        }

        private void mskTelefoneCadastro_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtUsuarioCadastro.Focus();
                txtUsuarioCadastro.SelectAll();
            }
        }

        private void txtUsuarioCadastro_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenhaCadastro.Focus();
                txtSenhaCadastro.SelectAll();
            }
        }

        private void txtSenhaCadastro_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) ;
        }

        private void btnSalvarCadastro_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void Save()
        {
            // Deixando todos os alertas invisíveis
            lblAlertaCampos.Visible = false;
            lblAlertaSalvo.Visible = false;
            lblAlertaEmaiExiste.Visible = false;
            lblAlertaUsuarioExiste.Visible = false;

            // Verificando se as caixas de texto estão vazias
            if (txtNomeCadastro.Text.Trim() == "" || txtEmailCadastro.Text.Trim() == ""
                || mskTelefoneCadastro.Text.Trim() == "()-"
                || txtUsuarioCadastro.Text.Trim() == "" || txtSenhaCadastro.Text.Trim() == "")
            {
                lblAlertaCampos.Visible = true;
                return;
            }

            // Verificando se o email já existe
            foreach (Usuario u in UsuarioRepository.FindAll())
            {
                if (u.Email == txtEmailCadastro.Text)
                {
                    lblAlertaEmaiExiste.Visible = true;
                    txtEmailCadastro.Focus();
                    txtEmailCadastro.SelectAll();
                    return;
                }
            }          

            // Verificando se o nome de usuário já existe 
            foreach (Credencial c in CredencialRepository.FindAll())
            {
                if (c.Nome == txtUsuarioCadastro.Text)
                {
                    lblAlertaUsuarioExiste.Visible = true;
                    txtUsuarioCadastro.Focus();
                    txtUsuarioCadastro.SelectAll();
                    return;
                }
            }        

            Credencial novaCredencial = new Credencial()
            {
                Nome = txtUsuarioCadastro.Text,
                Senha = txtSenhaCadastro.Text,
                Gerente = chkGerenteCadastro.Checked
            };

            Usuario novoUsuario = new Usuario()
            {
                Nome = txtNomeCadastro.Text,
                Email = txtEmailCadastro.Text,
                Telefone = mskTelefoneCadastro.Text,
                Credencial = novaCredencial
            };

            UsuarioRepository.SaveOrUpdate(novoUsuario);
            lblAlertaSalvo.Visible = true;
            
            // Limpa todos os campos após salvar
            txtNomeCadastro.Clear();
            txtEmailCadastro.Clear();
            mskTelefoneCadastro.Clear();
            txtUsuarioCadastro.Clear();
            txtSenhaCadastro.Clear();
            chkGerenteCadastro.Checked = false;

            // volta o foco para o primeiro campo
            txtNomeCadastro.Focus();
            lblAlertaSalvo.Visible = true;                                         
        }

        private void chkGerenteCadastro_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblAlertaSalvo_Click(object sender, EventArgs e)
        {

        }

        private void txtNomeCadastro_TextChanged(object sender, EventArgs e)
        {
            lblAlertaCampos.Visible = false;
            lblAlertaSalvo.Visible = false;
            lblAlertaEmaiExiste.Visible = false;         
            lblAlertaUsuarioExiste.Visible = false;

        }

        private void txtEmailCadastro_TextChanged(object sender, EventArgs e)
        {
            lblAlertaCampos.Visible = false;
            lblAlertaSalvo.Visible = false;
            lblAlertaEmaiExiste.Visible = false;
            lblAlertaUsuarioExiste.Visible = false;
        }

        private void mskTelefoneCadastro_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            lblAlertaCampos.Visible = false;
            lblAlertaSalvo.Visible = false;
            lblAlertaEmaiExiste.Visible = false;
            lblAlertaUsuarioExiste.Visible = false;
        }

        private void txtUsuarioCadastro_TextChanged(object sender, EventArgs e)
        {
            lblAlertaCampos.Visible = false;
            lblAlertaSalvo.Visible = false;
            lblAlertaEmaiExiste.Visible = false;
            lblAlertaUsuarioExiste.Visible = false;
        }

        private void txtSenhaCadastro_TextChanged(object sender, EventArgs e)
        {
            lblAlertaCampos.Visible = false;
            lblAlertaSalvo.Visible = false;
            lblAlertaEmaiExiste.Visible = false;
            lblAlertaUsuarioExiste.Visible = false;
        }
    }
}
