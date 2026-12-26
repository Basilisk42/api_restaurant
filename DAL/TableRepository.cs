using DAL.Helper;
using model;
using Model;
using System.Data;
namespace DAL
{
    public class TableRepository: ITableRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public TableRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public Guid Create(TableModel model) =>
    _dbHelper.ExecuteScalar<Guid>("sp_createtable",
        new { model.Tablename, model.Tablesize },
        CommandType.StoredProcedure);
        public bool Update(TableModel model) => Save("sp_updatetable", model);
        private bool Save(string procedureName, TableModel model)
        {
            _dbHelper.Execute(procedureName, new
            {
                model.tableid,
                model.Tablename,
                model.Tablesize,
            }, CommandType.StoredProcedure);
            return true;
        }
        public List<TableModel> GetDataAll() =>
            _dbHelper.Query<TableModel>("sp_slttable",
                commandType: CommandType.StoredProcedure).ToList();
        public TableModel GetById(string id) =>
            _dbHelper.QueryFirstOrDefault<TableModel>("sp_slttabledetail",
                new { tableid = id }, CommandType.StoredProcedure);
    }
}
