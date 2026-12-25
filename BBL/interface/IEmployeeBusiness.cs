using Model;

namespace BBL
{
    public partial interface IEmployeeBusiness
    {
        Guid Create(EmployeeModel model);
        bool Update(EmployeeModel model);
        List<EmployeeModel> GetDataAll();
    }
}
