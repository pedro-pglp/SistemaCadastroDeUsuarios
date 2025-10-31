using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemC
{
    public class Usuario
    {
        [Key]
        public UInt32 Id { get; set; }

        [Required]
        [MaxLength(45)]
        public String? Nome { get; set; }
        public String? Telefone { get; set; }

        [Required]
        [StringLength(250)]
        public String? Email { get; set; }
        public Credencial? Credencial { get; set; }

        public override string ToString()
        {
            return Id
               + ", " + Nome
               + ", Credencial: " + Credencial?.Id;
        }

    }
}
