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
        bool Create(TablesModel model);
        bool Update(TablesModel model);
        List<TablesModel> GetDataAll();
    }
}