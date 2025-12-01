using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp13;

namespace WinFormsApp13
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public ICollection<SalesRecord> SalesRecords { get; set; } = new List<SalesRecord>();
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        public ICollection<SalesRecord> SalesRecords { get; set; } = new List<SalesRecord>();
    }

    public class SalesRecord
    {
        // Renamed to follow EF Core conventions: <EntityName>Id or Id
        public int SalesRecordId { get; set; }

        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public DateTime SaleDate { get; set; }

        public Customer? Customer { get; set; }
        public Product? Product { get; set; }
    }
}
