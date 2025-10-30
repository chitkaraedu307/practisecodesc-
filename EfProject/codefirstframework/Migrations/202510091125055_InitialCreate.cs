namespace codefirstframework.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Departments",
                c => new
                    {
                        DeptID = c.Int(nullable: false, identity: true),
                        DepartementName = c.String(nullable: false, maxLength: 20),
                        Manager = c.String(maxLength: 20),
                        DepartmentEdit = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                    })
                .PrimaryKey(t => t.DeptID);
            
            CreateTable(
                "dbo.Employees",
                c => new
                    {
                        EmpID = c.String(nullable: false, maxLength: 10),
                        EmpName = c.String(maxLength: 20),
                        DeptID = c.Int(nullable: false),
                        Salary = c.Int(nullable: false),
                        DOB = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.EmpID)
                .ForeignKey("dbo.Departments", t => t.DeptID, cascadeDelete: true)
                .Index(t => t.DeptID);
            
            CreateTable(
                "dbo.IPLs",
                c => new
                    {
                        Teamid = c.String(nullable: false, maxLength: 128),
                        TeamName = c.String(nullable: false, maxLength: 20, unicode: false),
                        Captain = c.String(nullable: false, maxLength: 20, unicode: false),
                        state = c.String(maxLength: 20, unicode: false),
                        Budget = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Teamid);
            
            CreateTable(
                "dbo.Menus",
                c => new
                    {
                        MenuID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Description = c.String(),
                        price = c.Int(nullable: false),
                        Type = c.String(),
                    })
                .PrimaryKey(t => t.MenuID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Employees", "DeptID", "dbo.Departments");
            DropIndex("dbo.Employees", new[] { "DeptID" });
            DropTable("dbo.Menus");
            DropTable("dbo.IPLs");
            DropTable("dbo.Employees");
            DropTable("dbo.Departments");
        }
    }
}
