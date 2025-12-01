using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp13
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<SalesRecord> SalesRecords => Set<SalesRecord>();

        // Edit this connection string if you want to use a different server
        private const string ConnectionString = @"Data Source=DESKTOP-IRU9U7F;Initial Catalog=SmartMartDb;Integrated Security=True;Trust Server Certificate=True";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }

        public AppDbContext()
        {
            // Ensure DB exists & seed sample data
            Database.EnsureCreated();
            SeedIfEmpty();
        }

        private void SeedIfEmpty()
        {
            if (Customers.Any() || Products.Any() || SalesRecords.Any())
                return;


            var c1 = new Customer { Name = "Ali Khan", City = "Lahore" };
            var c2 = new Customer { Name = "Nida Malik", City = "Karachi" };
            var c3 = new Customer { Name = "Bilal Ahmed", City = "Islamabad" };
            Customers.AddRange(c1, c2, c3);
            SaveChanges();

            var p1 = new Product { ProductName = "Milk 1L", Category = "Dairy" };
            var p2 = new Product { ProductName = "Bread", Category = "Bakery" };
            var p3 = new Product { ProductName = "Eggs 12pc", Category = "Dairy" };
            var p4 = new Product { ProductName = "Shampoo 200ml", Category = "Personal Care" };
            Products.AddRange(p1, p2, p3, p4);
            SaveChanges();
            SalesRecords.AddRange(
                new SalesRecord { CustomerId = c1.CustomerId, ProductId = p1.ProductId, SaleDate = DateTime.Today.AddDays(-5) },
                new SalesRecord { CustomerId = c1.CustomerId, ProductId = p2.ProductId, SaleDate = DateTime.Today.AddDays(-4) },
                new SalesRecord { CustomerId = c2.CustomerId, ProductId = p3.ProductId, SaleDate = DateTime.Today.AddDays(-2) },
                new SalesRecord { CustomerId = c2.CustomerId, ProductId = p1.ProductId, SaleDate = DateTime.Today.AddDays(-1) },
                new SalesRecord { CustomerId = c1.CustomerId, ProductId = p4.ProductId, SaleDate = DateTime.Today } // total 5
            );
            SaveChanges();
        }
    }
}

    public partial class SmartMartDb : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                CustomerId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                City = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.CustomerId);
            });

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                ProductId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.ProductId);
            });

        migrationBuilder.CreateTable(
            name: "SalesRecords",
            columns: table => new
            {
                SalesRecordId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CustomerId = table.Column<int>(type: "int", nullable: false),
                ProductId = table.Column<int>(type: "int", nullable: false),
                SaleDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesRecords", x => x.SalesRecordId);
                table.ForeignKey(
                    name: "FK_SalesRecords_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "CustomerId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SalesRecords_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "ProductId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SalesRecords_CustomerId",
            table: "SalesRecords",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesRecords_ProductId",
            table: "SalesRecords",
            column: "ProductId");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SalesRecords");

        migrationBuilder.DropTable(
            name: "Customers");

        migrationBuilder.DropTable(
            name: "Products");
    }
}


}
