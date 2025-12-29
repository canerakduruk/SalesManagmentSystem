using System;
using System.Collections.Generic;
using System.Text;

namespace SalesManagmentSystem.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string? BarcodeNo { get; set; }
        public string? ProductName { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
