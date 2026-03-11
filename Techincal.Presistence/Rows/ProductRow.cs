using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Serenity.ComponentModel;
using Serenity.Data;
using Serenity.Data.Mapping;
using Store.Domain.Entities;


namespace Store.Presistence.Rows
{
    [ConnectionKey("Default"),Module("Product"), TableName("Products")]
    [DisplayName("Product"), InstanceName("Product")]

    public sealed class ProductRow : Row<ProductRow.RowFields>, IIdRow
    {

    }


}
