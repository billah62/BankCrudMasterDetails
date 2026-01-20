using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BankCrudMigration.Models
{
    public class Transaction
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int tran_id { get; set; }
        [ForeignKey("Customer")]
        public int cust_id { get; set; }
        [ForeignKey("Account")]
        public int acc_id { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual Account Account { get; set; }
    }
}