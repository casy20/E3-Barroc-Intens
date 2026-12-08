using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace E3_Barroc_Intens.Data
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=localhost;port=3306;database=E3_Barroc_Intens;user=root;password=",
                ServerVersion.Parse("8.0.30")
            );
        }
    }
}
