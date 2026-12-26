using Model;

namespace DAL
{
    public partial interface IEmployeeRepository
    {
        Guid Create(EmployeeModel model);
        bool Update(EmployeeModel model);
        List<EmployeeModel> GetDataAll();
        EmployeeModel GetById(string id);
    }
}
