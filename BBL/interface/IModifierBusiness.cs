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
        Guid Create(ModifierModel model);
        bool Update(ModifierModel model);
        List<ModifierModel> GetDatabyID(Guid id);
    }
}
