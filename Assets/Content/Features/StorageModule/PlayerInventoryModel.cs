using System.Linq;
using Content.Features.StorageModule.Scripts;

namespace Content.Features.StorageModule
{
    public class PlayerInventoryModel
    {
        public IStorage Storage { get; }

        public PlayerInventoryModel(IStorageFactory storageFactory)
        {
            Storage = storageFactory.GetStorage();
        }
        
        public bool TryUseHealPotion(out float healAmount)
        {
            var item = Storage.GetAllItems().FirstOrDefault(i => i.ItemType == ItemType.Potion);
            if (item == null)
            {
                healAmount = 0;
                return false; 
            }
            Storage.RemoveItem(item);
            healAmount = 100;
            return true;
        }
    }
}