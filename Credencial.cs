using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemC
{
    public class Credencial
    {
        public UInt32 Id { get; set; }
        public Usuario UsuarioRelacional { get; set; }
        public String Senha { get; set; }
        public String Usuario { get; set; }
    }
}
