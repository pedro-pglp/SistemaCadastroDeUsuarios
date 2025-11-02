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
        private static Login? _instance;
        private Usuario _usuarioRelacional;

        private Login()
        {
            InitializeComponent();
        }

        public static Login GetInstance()
        {
            return _instance ?? (_instance = new Login());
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
                // Lista Credencial
                List<Credencial> _credenciais = new List<Credencial>();
                _credenciais = CredencialRepository.FindAllWithUsuario();

                // Mover foco para usuário
                txtUsuario.Focus();
                txtUsuario.SelectAll();

                // controla se o usuário existe
                bool usuarioEncontrado = false; 

                foreach (Credencial u in _credenciais)
                {
                    if (u.Nome == txtUsuario.Text)
                    {
                        usuarioEncontrado = true;

                        if (u.Senha == Credencial.ComputeSHA256(txtSenha.Text, Credencial.SALT))
                        {
                            _usuarioRelacional = u.Usuario;

                            // Atualizar a data/hora do último acesso
                            //Usuario.Credencial.UltimoAcesso = DateTime.Now;

                            // limpa o formulario
                            txtUsuario.Clear();
                            txtSenha.Clear();


                            // fecha janela atual   
                            Hide();

                            // abre janela do sistema
                            //new Sistema().Show();
                            Sistema.GetInstance(_usuarioRelacional).Show();


                        }
                        else
                        {
                            // mostra alerta se tiver errado
                            txtUsuario.Clear();
                            txtSenha.Clear();
                            lblAlerta.Visible = true;

                        }

                        break;
                    }
                }
                // Caso nenhum usuário tenha sido encontrado:
                if (!usuarioEncontrado)
                {
                    txtUsuario.Clear();
                    txtSenha.Clear();
                    lblAlerta.Visible = true;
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

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {
            lblAlerta.Hide();
        }

        private void lblAlerta_Click(object sender, EventArgs e)
        {

        }
    }
}
   

