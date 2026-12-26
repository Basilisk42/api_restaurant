using model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public partial interface ITableRepository
    {
        Guid Create(TableModel model);
        bool Update(TableModel model);
        List<TableModel> GetDataAll();
        TableModel GetById(string Id);
    }
}