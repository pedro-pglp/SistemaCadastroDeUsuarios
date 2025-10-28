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
        private static Login _instance;
        private Usuario _usuario;

        public Login()
        {
            InitializeComponent();

            _usuario = new Usuario();
            Credencial cred = new Credencial();
            
            _usuario.Credencial = cred;
            _usuario.Credencial.User = "admin"; 
            _usuario.Nome = "Administrador";        
            _usuario.Credencial.Senha = "Adm123";
            _usuario.Credencial.Gerente = true;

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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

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
                        && senhaDigitadaHash == _usuario.Credencial.Senha)  ;
                
              if (txtUsuario.Text == _usuario.Credencial.User
                    && txtSenha.Text == _usuario.Credencial.Senha)
                {
                    // Atualizar a data/hora do último acesso
                    _usuario.Credencial.UltimoAcesso = DateTime.Now;

                    // limpa o formulario
                    txtUsuario.Clear();
                    txtSenha.Clear();

                    // move foco para usuario  
                    txtUsuario.Focus();

                    // fecha janela atual   
                      Hide();

                    // abre janela do sistema
                     Sistema.GetInstance(_usuario).Show();

                    this.Show();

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

    }
}
   

