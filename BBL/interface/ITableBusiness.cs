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
        TableModel GetById(string id);
        List<TableModel> GetDataAll();
    }
}
