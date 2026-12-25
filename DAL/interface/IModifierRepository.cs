using Model;

namespace DAL
{
    public partial interface IModifierRepository
    {
        Guid Create(ModifierModel model, Guid existingItem);
        bool Update(ModifierModel model);
        ModifierModel GetDatabyID(string id);
    }
}

