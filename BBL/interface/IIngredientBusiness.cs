using model;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public partial interface IingredientBusiness
    {
        Guid Create(ingredientModel model);
        List<ingredientModel> GetDataAll();
        ingredientModel GetByID(string id);
    }
}