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
        private sealed class ItemModifiers
        {
            public Guid itemid { get; set; }
            public string Itemname { get; set; }
            public string Itemtype { get; set; }
            public byte[] Itemimage { get; set; }
            public string listjson_modifiers { get; set; }
            public long RecordCount { get; set; }
        }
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
        public Menu_ItemModel GetDatabyID(string id)
        {
            var row = _dbHelper.QueryFirstOrDefault<ItemModifiers>("sp_sltitemdetail",
                new { itemid = id }, CommandType.StoredProcedure);
            return ToModel(row);
        }
        private static Menu_ItemModel ToModel(ItemModifiers row)
        {
            if (row == null) return null;
            return new Menu_ItemModel
            {
                itemid = row.itemid,
                Itemname = row.Itemname,
                Itemtype = row.Itemtype,
                Itemimage = row.Itemimage,
                listjson_modifier = string.IsNullOrWhiteSpace(row.listjson_modifiers)
                    ? null
                    : row.listjson_modifiers.Replace("$", "")
                        .DeserializeObject<List<ModifierModel>>()
            };
        }
    }
}
