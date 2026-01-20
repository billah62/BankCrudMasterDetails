namespace BankCrudMigration.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Accounts",
                c => new
                    {
                        acc_id = c.Int(nullable: false, identity: true),
                        acc_type = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.acc_id);
            
            CreateTable(
                "dbo.Transactions",
                c => new
                    {
                        tran_id = c.Int(nullable: false, identity: true),
                        cust_id = c.Int(nullable: false),
                        acc_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.tran_id)
                .ForeignKey("dbo.Accounts", t => t.acc_id, cascadeDelete: true)
                .ForeignKey("dbo.Customers", t => t.cust_id, cascadeDelete: true)
                .Index(t => t.cust_id)
                .Index(t => t.acc_id);
            
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        cust_id = c.Int(nullable: false, identity: true),
                        cust_name = c.String(nullable: false, maxLength: 50),
                        age = c.Int(nullable: false),
                        dateOfBirth = c.DateTime(nullable: false),
                        isStudent = c.String(nullable: false),
                        picture = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.cust_id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Transactions", "cust_id", "dbo.Customers");
            DropForeignKey("dbo.Transactions", "acc_id", "dbo.Accounts");
            DropIndex("dbo.Transactions", new[] { "acc_id" });
            DropIndex("dbo.Transactions", new[] { "cust_id" });
            DropTable("dbo.Customers");
            DropTable("dbo.Transactions");
            DropTable("dbo.Accounts");
        }
    }
}
