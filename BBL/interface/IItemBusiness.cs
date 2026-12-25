using model;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public partial interface IItemBusiness
    {
        Guid Create(Menu_ItemModel model);
        bool Update(Menu_ItemModel model);
        List<Menu_ItemModel> GetDataAll();
        Menu_ItemModel GetDataByID(string id);
    }
}
