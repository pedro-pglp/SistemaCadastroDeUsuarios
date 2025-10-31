using System;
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
    public partial class Sistema : Form
    {
        private static Sistema? _instance;

        private Sistema(Usuario usuario)
        {
            InitializeComponent();

            Text = "SistemaC [v0.1] / " + usuario.Nome;
            mnuCadastroAdmin.Enabled = usuario.Credencial.Administrador;
        }

        public static Sistema GetInstance(Usuario usuario)
        {
            //if (_instance == null)
            //{
            //    _instance = new Sistema(usuario);
            //}
            //return _instance;

            return new Sistema(usuario);
        }


        private void arquivoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void relatórioToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mnuArquivoSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Sistema_FormClosing(object sender, FormClosingEventArgs e)
        {
            Login.GetInstance().Show();
        }
    }
}
