using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace BankSystemEFCore.Context;

public class AppDbContext:DbContext
{
    public DbSet<Models.CreditType> CreditTypes { get; set; }
    public DbSet<Models.Credit> Credits { get; set; }
    public DbSet<Models.Card> Cards { get; set; }
    public DbSet<Models.Customer> Customers { get; set; }
    public DbSet<Models.CardType> CardTypes { get; set; }

    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(ConnectionStrings.defaultConnection);
       base.OnConfiguring(optionsBuilder);
    }

}
