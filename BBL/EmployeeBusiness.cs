using DAL;
using Model;

namespace BBL
{
    public partial class EmployeeBusiness : IEmployeeBusiness
    {
        private IEmployeeRepository _res;
        public EmployeeBusiness(IEmployeeRepository EmployeesGroupRes)
        {
            _res = EmployeesGroupRes;
        }
        public Guid Create(EmployeeModel model) => _res.Create(model);
        public bool Update(EmployeeModel model)
        {
            return _res.Update(model);
        }
        public List<EmployeeModel> GetDataAll()
        {
            return _res.GetDataAll();
        }
        public EmployeeModel GetByID(string id)
        {
            return _res.GetById(id);
        }
    }
}
