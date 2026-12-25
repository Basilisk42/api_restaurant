using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using Model;

namespace BBL
{
    public partial class ModifierBusiness : IModifierBusiness
    {
        private IModifierRepository _res;
        public ModifierBusiness(IModifierRepository res)
        {
            _res = res;
        }
        public Guid Create(ModifierModel model,Guid existingItem)
        {
            model.modifierid = Guid.NewGuid();
            if (model.listjson_ingredient != null)
            {
                foreach (var item in model.listjson_ingredient)
                {
                    item.modifierid = model.modifierid;
                    item.reqingredientid = Guid.NewGuid();
                }

            }
            return _res.Create(model, existingItem);
        }
        public bool Update(ModifierModel model)
        {
            if (model.listjson_ingredient != null)
            {
                foreach (var item in model.listjson_ingredient)
                {
                    item.modifierid = model.modifierid;
                    if (item.status == 1)
                    {
                        item.reqingredientid = Guid.NewGuid();
                    }
                }
            }
            return _res.Update(model);
        }
        public ModifierModel GetDatabyID(string id)
        {
            return _res.GetDatabyID(id);
        }
    }
}
