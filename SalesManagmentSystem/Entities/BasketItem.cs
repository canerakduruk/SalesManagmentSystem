using System;
using System.Collections.Generic;
using System.Text;

namespace SalesManagmentSystem.Entities
{
    public class BasketItem
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal UnitPrice { get; set; } 
        public int Quantity { get; set; }       

        public decimal TotalPrice
        {
            get { return UnitPrice * Quantity; }
        }
    }
}