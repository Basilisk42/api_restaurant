using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using model;

namespace BBL
{
    public partial interface ITableBusiness
    {
        Guid Create(TableModel model);
        bool Update(TableModel model);
        List<TableModel> GetDataAll();
    }
}
