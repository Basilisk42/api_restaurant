using Model;

namespace BBL
{
    public partial interface IEmployeeBusiness
    {
        Guid Create(EmployeeModel model);
        bool Update(EmployeeModel model);
        EmployeeModel GetByID(string id);
        List<EmployeeModel> GetDataAll();
    }
}
