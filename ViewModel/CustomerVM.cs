using BankCrudMigration.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BankCrudMigration.ViewModel
{
    public class CustomerVM
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int cust_id { get; set; }
        [StringLength(50)]
        [Required, Display(Name = "Customer Name")]
        public string cust_name { get; set; }
        [Required]
        public int age { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime dateOfBirth { get; set; }
        [Required]
        public string isStudent { get; set; }
        [MaxLength]
        public string picture { get; set; }
        public HttpPostedFileBase pictureFile { get; set; }
        public virtual IList<Transaction> Transactions { get; set; }
    }
}