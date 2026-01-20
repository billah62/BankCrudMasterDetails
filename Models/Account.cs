using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BankCrudMigration.Models
{
    public class Account
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int acc_id { get; set; }
        [Required, Display(Name = "Account Type")]
        public string acc_type { get; set; }
        public virtual IList<Transaction> Transactions { get; set; }
    }
}