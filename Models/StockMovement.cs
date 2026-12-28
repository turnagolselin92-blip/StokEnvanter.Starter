using System;
using System.ComponentModel.DataAnnotations;

namespace StokEnvanter.Starter.Models
{
    public class StockMovement
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int QuantityChange { get; set; }

        public DateTime MovementDate { get; set; }

        public Product? Product { get; set; }
    }
}
