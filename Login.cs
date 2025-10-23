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
    public partial class Login : Form
    {
        private static Login _instance;
        private Usuario _usuario;

        public Login()
        {
            InitializeComponent();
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
              if (txtUsuario.Text == _usuario.Credencial.Usuario
                    && txtSenha.Text == _usuario.Credencial.Senha)
                {
                    // limpa o formulario
                    txtUsuario.Clear();
                    txtSenha.Clear();

                    // move foco para usuario  
                    txtUsuario.Focus();

                    // fecha janela atual   
                    // Hide();

                    // abre janela do sistema
                    // Sistema.GetInstance(_usuario).Show();

                
                }
              else
                {
                    // mostra alerta se tiver errado
                    lblAlerta.Visible = true;
                    txtUsuario.Focus();
                    txtUsuario.SelectAll();
                }
            }
        }

    }
}
   

