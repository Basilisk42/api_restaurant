using DAL.Helper;
using model;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ItemRepository: IItemRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public ItemRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public Guid Create(Menu_ItemModel model) =>
    _dbHelper.ExecuteScalar<Guid>("sp_createitem",
        new { model.Itemname, model.Itemtype, model.Itemimage },
        CommandType.StoredProcedure);
        public bool Update(Menu_ItemModel model) => Save("sp_updateitem", model);
        private bool Save(string procedureName, Menu_ItemModel model)
        {
            _dbHelper.Execute(procedureName, new
            {
                model.itemid,
                model.Itemname,
                model.Itemimage,
                model.Itemtype,
            }, CommandType.StoredProcedure);
            return true;
        }
        public List<Menu_ItemModel> GetDataAll() =>
            _dbHelper.Query<Menu_ItemModel>("sp_sltitem",
                commandType: CommandType.StoredProcedure).ToList();
        public Menu_ItemModel GetDatabyID(string id) =>
            _dbHelper.QueryFirstOrDefault<Menu_ItemModel>("sp_sltitemdetail",
                new { itemid = id }, CommandType.StoredProcedure);

    }
}
