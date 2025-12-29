using System;
using System.Collections.Generic;
using System.Text;

namespace SalesManagmentSystem.Entities
{
    public class Sale
    {
        public int SaleId { get; set; }
        public DateTime SaleDate { get; set; } 
        public decimal TotalAmount { get; set; }

        public int? CustomerId { get; set; }
    }
}