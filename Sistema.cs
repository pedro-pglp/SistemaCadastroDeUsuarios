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
        private static Sistema _instance;
        private Usuario _usuarioAutenticado;

        private Sistema(Usuario usario)
        {
            InitializeComponent();

                _usuarioAutenticado = usario;

            Text = "SistemaC [v0. 1} / {usuario.Nome}";
            mnuUsuarioCredencial.Enabled = Usuario.Credencial != null && Usuario.Credencial.Gerente; 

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

        }
    }
}
