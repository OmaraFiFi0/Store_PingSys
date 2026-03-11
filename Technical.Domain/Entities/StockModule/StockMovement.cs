using Store.Domain.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Entities.StockModule
{
    public class StockMovement:BaseEntity<int>
    {
        // Ignore IsActive
        public int Quantity { get; set; }

        public MovementType MovementType { get; set; }

        public DateTime MovementDate { get; set; } = DateTime.Now;

        public string? Notes { get; set; }

        public int InsertUserId { get; set; }

        #region RelationShip
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        #endregion

    }
}
