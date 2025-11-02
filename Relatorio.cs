using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace SistemC
{
    public partial class Relatorio : Form
    {
        private static Relatorio? _instance;

        private Relatorio()
        {
            InitializeComponent();
            List<Usuario> usuarios = UsuarioRepository.FindAllWhithCredencial();

            var listaFormatada = usuarios.Select(u => new
            {
                Exibicao =
                $"{u.Nome,-15} | " +
                $"{u.Email,-25} | " +
                $"{u.Telefone,-15} | " +
                $"{(u.Credencial?.Gerente == true ? "Gerente" : "Usuário"),-10} | " +
                $"{(u.Credencial?.UltimoAcesso != null ? u.Credencial.UltimoAcesso.ToString("dd/MM/yyyy HH:mm") : "Sem acesso")}",
                Usuario = u
            }).ToList();

            lstUsuarios.DataSource = listaFormatada;

            lstUsuarios.DisplayMember = "Exibicao";

            lstUsuarios.ValueMember = "Usuario";
        }

        public static Relatorio GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
                _instance = new Relatorio();

            return _instance;
        }

        private void lstUsuarios_Click(object sender, EventArgs e)
        {
            var selecionado = lstUsuarios.SelectedItem;

            if (selecionado != null)
            {

                var propUsuario = selecionado.GetType().GetProperty("Usuario");
                Usuario usuario = (Usuario)propUsuario.GetValue(selecionado, null);

                MessageBox.Show(
                    $"Nome: {usuario.Nome}\n" +
                    $"E-mail: {usuario.Email}\n" +
                    $"Telefone: {usuario.Telefone}\n" +
                    $"Gerente: {(usuario.Credencial?.Gerente == true ? "Sim" : "Não")}\n" +
                    $"Último acesso: {(usuario.Credencial?.UltimoAcesso.ToString("dd/MM/yyyy HH:mm:ss") ?? "—")}",
                    "Detalhes do Usuário",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
            }
        }
    }
}
