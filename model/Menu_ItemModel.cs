namespace Model
{
    public class Menu_ItemModel
    {
        public Guid itemid { get; set; }
        public string Itemname { get; set; }
        public string Itemtype { get; set; }
        public byte[]? Itemimage {  get; set; }
        public List<ModifierModel>? listjson_modifier { get; set; }

    }
}