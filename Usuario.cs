using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemC
{
    public class Usuario
    {
        [Key]
        public UInt64 Id { get; set; }

        [Required]
        [MaxLength(45)]
        public String? Nome { get; set; }

        [MaxLength(15)]
        public String? Telefone { get; set; }

        [Required]
        [StringLength(250)]
        public String? Email { get; set; }

        private Credencial _credencial;

        [ForeignKey("credencial_id")]
        public Credencial Credencial
        {
            get => _credencial;
            
            set
            {
                value.Usuario = this;
                _credencial = value;
            }
        }

  
        public override String? ToString()
        {
            return Nome;            
        }

    }
}
