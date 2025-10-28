using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Data.Common;
using System.Data.Entity;

namespace SistemC
{
    public class Repository : DbContext
    {
        private static MySqlConnection _databaseConnection;

        private static readonly String _conectionParams = "@server=127.0.0.1;port=3307;uid=root;pwd=;database=SistemC";

        public Repository() => Database.EnsureCreated();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(_conectionParams);
        }


    }
}
