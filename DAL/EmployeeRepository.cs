using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public EmployeeRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public Guid Create(EmployeeModel model) =>
    _dbHelper.ExecuteScalar<Guid>("sp_createemployee",
        new { model.employeename, model.employeepos, model.eusername, model.epassword },
        CommandType.StoredProcedure);
        public bool Update(EmployeeModel model) => Save("sp_updateemployee", model);
        private bool Save(string procedureName, EmployeeModel model)
        {
            _dbHelper.Execute(procedureName, new
            {
                model.employeeid,
                model.employeename,
                model.employeepos,
                model.eusername,
                model.epassword,
            }, CommandType.StoredProcedure);
            return true;
        }
        public List<EmployeeModel> GetDataAll() =>
            _dbHelper.Query<EmployeeModel>("sp_sltemployee",
                commandType: CommandType.StoredProcedure).ToList();
        public EmployeeModel GetById(string id)=>
            _dbHelper.QueryFirstOrDefault<EmployeeModel>("sp_sltemployeedetail",
                new { employeeid = id }, CommandType.StoredProcedure);
    }
}
