using DAL.Helper;
using model;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ModifierRepository : IModifierRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        private sealed class ModifierIngredient
        {
            public Guid modifierid { get; set; }
            public string modifiername { get; set; }
            public int modifierprice { get; set; }
            public Guid itemid { get; set; }
            public string listjson_ingredient { get; set; }
            public long RecordCount { get; set; }
        }
        public ModifierRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public Guid Create(ModifierModel model, Guid existingItem) =>
    _dbHelper.ExecuteScalar<Guid>("sp_createmodifier",
        new
        {
            itemid = existingItem, // Đổi tên thuộc tính thành itemid để khớp với @itemid trong SQL
            model.Modifiername,
            model.Modifierprice,
            listjson_ingredient = model.listjson_ingredient == null
                ? null
                : MessageConvert.SerializeObject(model.listjson_ingredient) // Bổ sung tham số JSON bị thiếu
        },
        CommandType.StoredProcedure);
        public bool Update(ModifierModel model) => Save("sp_updateModifier", model);
        private bool Save(string procedureName, ModifierModel model)
        {
            _dbHelper.Execute(procedureName, new
            {
                model.modifierid,
                model.Modifiername,
                model.Modifierprice,
                listjson_ingredient = model.listjson_ingredient == null
                    ? null
                    : MessageConvert.SerializeObject(model.listjson_ingredient)
            }, CommandType.StoredProcedure);
            return true;
        }
        public ModifierModel GetDatabyID(string id)
        {
            var row = _dbHelper.QueryFirstOrDefault<ModifierIngredient>("sp_sltmodifierdetail",
                new { modifierid = id }, CommandType.StoredProcedure);
            return ToModel(row);
        }
        private static ModifierModel ToModel(ModifierIngredient row)
        {
            if (row == null) return null;
            return new ModifierModel
            {
                modifierid = row.modifierid,
                Modifiername = row.modifiername,
                itemid = row.itemid,
                Modifierprice = row.modifierprice,
                listjson_ingredient = string.IsNullOrWhiteSpace(row.listjson_ingredient)
                    ? null
                    : row.listjson_ingredient.Replace("$", "")
                        .DeserializeObject<List<ReqingredientModel>>()
            };
        }
    }
}
