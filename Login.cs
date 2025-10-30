using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace SistemC
{
    public partial class Login : Form
    {
        private static Login? _instance;
        private Usuario _usuario;

        public Login()
        {
            InitializeComponent();

            if (lblAlerta != null) lblAlerta.Visible = false;
        }

        public static Login GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Login();
            }
            return _instance;
        }



        private void txtUsuario_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
                txtSenha.SelectAll();
            }
        }

        private void txtSenha_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                String senhaDigitadaHash = Credencial.ComputeSHA256(txtSenha.Text, Credencial.SALT);

                if (txtUsuario.Text == _usuario.Credencial.User
                    && senhaDigitadaHash == _usuario.Credencial.Senha)

                // Mover foco para usuário
                txtUsuario.Focus();
                txtUsuario.SelectAll();

                // validar usuario   
                if (txtUsuario.Text == _usuario.Credencial.User
                      && txtSenha.Text == _usuario.Credencial.Senha)
                {
                    // Atualizar a data/hora do último acesso
                    _usuario.Credencial.UltimoAcesso = DateTime.Now;

                    // limpa o formulario
                    txtUsuario.Clear();
                    txtSenha.Clear();


                    // fecha janela atual   
                    Hide();

                    // abre janela do sistema
                    //new Sistema().Show();
                    Sistema mainForm = Sistema.GetInstance(_usuario);
                    mainForm.ShowDialog();
                }
                else
                {
                    txtSenha.Clear();
                    txtUsuario.Focus();

                    // mostra alerta se tiver errado
                    lblAlerta.Visible = true;
                    txtUsuario.Focus();
                    txtUsuario.SelectAll();
                }
            }
        }
        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            lblAlerta.Hide();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
   

