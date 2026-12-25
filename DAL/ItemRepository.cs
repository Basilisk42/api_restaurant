//using DAL.Helper;
//using model;
//using Model;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DAL
//{
//    public class ItemRepository
//    {
//        private readonly IDatabaseHelper _dbHelper;
//        public ItemRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
//        public Guid Create(Menu_ItemModel model) =>
//    _dbHelper.ExecuteScalar<Guid>("sp_createtable",
//        new { model.Itemname, model.Itemtype },
//        CommandType.StoredProcedure);
//        public bool Update(Menu_ItemModel model) => Save("sp_updatetable", model);
//        private bool Save(string procedureName, Menu_ItemModel model)
//        {
//            _dbHelper.Execute(procedureName, new
//            {
//                model.tableid,
//                model.Tablename,
//                model.Tablesize,
//            }, CommandType.StoredProcedure);
//            return true;
//        }
//        public List<Menu_ItemModel> GetDataAll() =>
//            _dbHelper.Query<Menu_ItemModel>("sp_slttable",
//                commandType: CommandType.StoredProcedure).ToList();
//    }
//}
