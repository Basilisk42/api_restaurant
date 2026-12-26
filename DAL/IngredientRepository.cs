using DAL.Helper;
using model;
using Model;
using System.Data;

namespace DAL
{
    public class ingredientRepository : IingredientRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public ingredientRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public Guid Create(ingredientModel model) =>
    _dbHelper.ExecuteScalar<Guid>("sp_createingredient",
        new { model.ingredientname },
        CommandType.StoredProcedure);
        public List<ingredientModel> GetDataAll() =>
            _dbHelper.Query<ingredientModel>("sp_sltingredient",
                commandType: CommandType.StoredProcedure).ToList();
        public ingredientModel GetById(string id) =>
            _dbHelper.QueryFirstOrDefault<ingredientModel>("sp_sltingredientdetail",
                new { ingredientid = id }, CommandType.StoredProcedure);
    }
}
