using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemC
{
    public class Usuario
    {
        public UInt32 Id { get; set; }
        public string Nome { get; set; }
        public String Telefone { get; set; }
        public String Email { get; set; }   
        public Boolean Administrador { get; set; }
        public Credencial Credencial { get; set; }

    }
}
