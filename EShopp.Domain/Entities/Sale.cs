using System;
using System.Collections.Generic;

namespace EShopp.Domain.Entities
{
    public class Sale : BaseEntity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
    }
}