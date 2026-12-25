//using BLL;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using DAL;
//using Model;

//namespace BBL
//{
//    public partial class ModifierBusiness: IModifierBusiness
//    {
//        private IModifierRepository _res;
//        public ModifierBusiness(IModifierRepository res)
//        {
//            _res = res;
//        }
//        public bool Create(ModifierModel model)
//        {
//            model.modifierid = Guid.NewGuid().ToString();
//            if (model.listjson_chitiet != null)
//            {
//                foreach (var item in model.listjson_chitiet)
//                {
//                    item.ma_hoa_don = model.ma_hoa_don;
//                    item.ma_chi_tiet = Guid.NewGuid().ToString();
//                }

//            }
//            return _res.Create(model);
//        }
//        public bool Update(ModifierModel model)
//        {
//            if (model.listjson_chitiet != null)
//            {
//                foreach (var item in model.listjson_chitiet)
//                    if (item.status == 1)
//                    {
//                        item.ma_hoa_don = model.ma_hoa_don;
//                        item.ma_chi_tiet = Guid.NewGuid().ToString();
//                    }
//            }
//            return _res.Update(model);
//        }
//        public bool Delete(string id)
//        {
//            return _res.Delete(id);
//        }
//        public ModifierModel GetDatabyID(string id)
//        {
//            return _res.GetDatabyID(id);
//        }
//    }
//}
