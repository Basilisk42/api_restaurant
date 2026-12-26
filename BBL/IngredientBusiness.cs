using DAL;
using model;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public partial class ingredientBusiness : IingredientBusiness
    {
        private IingredientRepository _res;
        public ingredientBusiness(IingredientRepository ingredientGroupRes)
        {
            _res = ingredientGroupRes;
        }
        public Guid Create(ingredientModel model) => _res.Create(model);
        public List<ingredientModel> GetDataAll()
        {
            return _res.GetDataAll();
        }
        public ingredientModel GetByID(string id)
        {
            return _res.GetById(id);
        }
    }
}
