using DAL;
using model;

namespace BBL
{
    public partial class TablesBusiness : ITableBusiness
    {
        private ITableRepository _res;
        public TablesBusiness(ITableRepository TablesGroupRes)
        {
            _res = TablesGroupRes;
        }
        public bool Create(TablesModel model)
        {
            return _res.Create(model);
        }
        public bool Update(TablesModel model)
        {
            return _res.Update(model);
        }
        public List<TablesModel> GetDataAll()
        {
            return _res.GetDataAll();
        }
    }
}
