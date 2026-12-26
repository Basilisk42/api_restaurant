using Model;

namespace DAL
{
    public partial interface IingredientRepository
    {
        Guid Create(ingredientModel model);
        List<ingredientModel> GetDataAll();
        ingredientModel GetById(string id);
    }
}
