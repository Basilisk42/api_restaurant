using Model;

namespace DAL
{
    public partial interface IModifierRepository
    {
        Guid Create(ModifierModel model);
        bool Update(ModifierModel model);
        ModifierModel GetDatabyID(string id);
    }
}

