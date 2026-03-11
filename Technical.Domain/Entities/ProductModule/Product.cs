using Store.Domain.Entities.CategoryModule;
using Store.Domain.Entities.StockModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Entities.ProductModule
{
    public class Product:BaseEntity<int>
    {

        public string ProductCode { get; set; } = default!;

        public string ProductName { get; set; } = default!;

        public int CurrentStock { get; set; }

        public int MinimumStock { get; set; }

        public decimal UnitPrice { get; set; }


        #region RelationShip
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<StockMovement> StockMovements { get; set; }=new List<StockMovement>();
        #endregion

    }
}
