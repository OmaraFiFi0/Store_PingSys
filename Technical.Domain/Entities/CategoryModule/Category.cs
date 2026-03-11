using Store.Domain.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Entities.CategoryModule
{
    public class Category:BaseEntity<int>   
    {
        public string CategoryName { get; set; } = default!;

        #region RelationShip

        public ICollection<Product> Products { get; set; }= new List<Product>();

        #endregion
    }
}
