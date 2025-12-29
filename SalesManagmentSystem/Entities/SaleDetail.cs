using System;
using System.Collections.Generic;
using System.Text;

namespace SalesManagmentSystem.Entities
{
    public class SaleDetail
    {
        public int DetailId { get; set; }
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; } 
        public int Quantity { get; set; }
    }
}