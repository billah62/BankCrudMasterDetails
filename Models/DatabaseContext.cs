using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace BankCrudMigration.Models
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext() : base("OnlineBankDB1")
        {

        }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

    }
}