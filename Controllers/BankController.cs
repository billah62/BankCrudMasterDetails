using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.IO;
using System.Web.Util;
using PagedList.Mvc;
using PagedList;
using BankCrudMigration.Models;
using BankCrudMigration.ViewModel;

namespace BankCrudMigration.Controllers
{
    public class BankController : Controller
    {
        // GET: Bank
        DatabaseContext db = new DatabaseContext();
        public ActionResult Index(string search, int? id)
        {
            var acc = db.Customers.Include(a=>a.Transactions.Select(s=>s.Account)).OrderByDescending(si=>si.cust_id).ToList();
            if (!string.IsNullOrEmpty(search))
            {
                acc = acc.Where(a => (a.cust_name?? "").Contains(search)).ToList();
            }
            return View(acc.ToPagedList(id ?? 1, 2));
        }

        public ActionResult Acctype(int? id)
        {
            ViewBag.account = new SelectList(db.Accounts.ToList(), "acc_id", "acc_type", id ?? 0);
            return PartialView("_AccType");
        }
        [HttpGet]
        [Route("create/new")]
        public ActionResult Create()
        {
            return PartialView("_Create");
        }
        [HttpPost]
        [Route("create/new")]
        public ActionResult Create(CustomerVM customerVM, int[] acc_id)
        {
            if (ModelState.IsValid)
            {
                var customer = new Customer()
                {
                    cust_name = customerVM.cust_name,
                    age = customerVM.age,
                    dateOfBirth = customerVM.dateOfBirth,
                    isStudent = customerVM.isStudent
                };
                HttpPostedFileBase file = customerVM.pictureFile;
                if (file != null)
                {
                    string filename = Path.Combine("/Image", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                    file.SaveAs(Server.MapPath(filename));
                    customer.picture = filename;
                }
                foreach (var acc in acc_id)
                {
                    var transaction = new Transaction()
                    {
                        Customer = customer,
                        cust_id = customerVM.cust_id,
                        acc_id = acc
                    };
                    db.Transactions.Add(transaction);
                }
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(customerVM);
        }

        [HttpGet]

        public ActionResult Edit(int? id)
        {
            var customer = db.Customers.Find(id);
            var customerVm = new CustomerVM()
            {
                cust_id = customer.cust_id,
                cust_name = customer.cust_name,
                age = customer.age,
                dateOfBirth = customer.dateOfBirth,
                isStudent = customer.isStudent,
                picture = customer.picture,
                Transactions = db.Transactions.Where(a => a.cust_id == customer.cust_id).ToList()
            };
            return PartialView("_Edit",customerVm);
        }
        [HttpPost]
        public ActionResult Edit(CustomerVM customerVm, int[] acc_id)
        {

            if (!ModelState.IsValid) return View(customerVm);
            var customer = db.Customers.Find(customerVm.cust_id);
            customer.cust_name = customerVm.cust_name;
            customer.age = customerVm.age;
            customer.dateOfBirth = customerVm.dateOfBirth;
            customer.isStudent = customerVm.isStudent;
            HttpPostedFileBase file = customerVm.pictureFile;
            if (file != null)
            {
                string filename = Path.Combine("/Image", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                file.SaveAs(Server.MapPath(filename));
                customer.picture = filename;
            }
            db.Transactions.RemoveRange(db.Transactions.Where(a => a.cust_id == customer.cust_id));
            foreach (var acc in acc_id)
            {
                var ed = db.Accounts.FirstOrDefault(a => a.acc_id == acc);
                if (ed != null)
                {
                    var transaction = new Transaction()
                    {
                        Customer = customer,
                        cust_id = customer.cust_id,
                        acc_id = acc
                    };
                    db.Transactions.Add(transaction);
                }
            }
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int? id)
        {
            var customer = db.Customers.Find(id);
            if (customer != null)
            {
                db.Transactions.RemoveRange(db.Transactions.Where(a => a.cust_id == customer.cust_id));
                db.Customers.Remove(customer);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}