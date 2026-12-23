using DAL.Helper;
using model;
using System.Data;
namespace DAL
{
    public class TableRepository: ITableRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public TableRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public Guid Create(TablesModel model) =>
    _dbHelper.ExecuteScalar<Guid>("sp_createtable",
        new { model.Tablename, model.Tablesize },
        CommandType.StoredProcedure);
        public bool Update(TablesModel model) => Save("sp_updatetable", model);
        private bool Save(string procedureName, TablesModel model)
        {
            _dbHelper.Execute(procedureName, new
            {
                model.Tableid,
                model.Tablename,
                model.Tablesize,
            }, CommandType.StoredProcedure);
            return true;
        }
        public List<TablesModel> GetDataAll() =>
            _dbHelper.Query<TablesModel>("sp_slttable",
                commandType: CommandType.StoredProcedure).ToList();
    }
}
