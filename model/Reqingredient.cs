using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ReqingredientModel
    {
        public Guid reqingredientid { get; set; }
        public Guid modifierid { get; set;}
        public Guid ingredientid { get; set; }
        public decimal Quantity {  get; set; }
        public int status { get; set; }
    }
}
