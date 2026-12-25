using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ModifierModel
    {
        public Guid modifierid { get; set; }
        public Guid itemid { get; set; }
        public string Modifiername { get; set; }
        public int Modifierprice { get; set; }
        public List<ReqingredientModel> listjson_ingredient { get; set; }
    }
}
