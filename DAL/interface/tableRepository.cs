using model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public partial interface ItableRepository
    {
        bool Create(TablesModel model);
        bool Update(TablesModel model);
        TablesModel GetDatabyID(string id);
        List<TablesModel> GetDataAll();
    }
}