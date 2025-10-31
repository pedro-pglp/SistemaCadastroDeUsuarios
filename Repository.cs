using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;




namespace SistemC
{
    public class Repository : DbContext
    {
        private static readonly String _conectionParams =
            "@server=127.0.0.1;port=3306;uid=root;pwd=;database=SistemC";

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Credencial> Credenciais { get; set; }

        public Repository()
        {
            if (Database.EnsureCreated())
            {
                Credencial adminCredencial = new Credencial()
                {
                    User = "Admin",
                    Senha = "Senha",
                    Administrador = true,
                };

                Usuario adminUsuario = new Usuario()
                {

                };
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseMySQL(_conectionParams);
        }


    }
}
