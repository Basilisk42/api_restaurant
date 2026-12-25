using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace BLL
{
    public partial interface IModifierBusiness
    {
        Guid Create(ModifierModel model, Guid existingItem);
        bool Update(ModifierModel model);
        ModifierModel GetDatabyID(string id);
    }
}