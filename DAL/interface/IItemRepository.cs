using model;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public partial interface IItemRepository
    {
        Guid Create(Menu_ItemModel model);
        bool Update(Menu_ItemModel model);
        List<Menu_ItemModel> GetDataAll();
        Menu_ItemModel GetDatabyID(string id);
    }
}
