using DAL;
using model;
using Model;

namespace BBL
{
    public partial class TableBusiness : ITableBusiness
    {
        private ITableRepository _res;
        public TableBusiness(ITableRepository TablesGroupRes)
        {
            _res = TablesGroupRes;
        }
        public Guid Create(TableModel model) => _res.Create(model);
        public bool Update(TableModel model)
        {
            return _res.Update(model);
        }
        public List<TableModel> GetDataAll()
        {
            return _res.GetDataAll();
        }
        public TableModel GetById(string id)
        {
            return _res.GetById(id);
        }
    }
}
