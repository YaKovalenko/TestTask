using System.Linq;
using Content.Features.StorageModule.Scripts;

namespace Content.Features.PlayerStatsModule.Scripts
{
    public class PlayerInventoryModel
    {
        private IStorage _playerStorage;
        
        public IStorage PlayerStorage => _playerStorage;
        
        public PlayerInventoryModel(IStorageFactory storageFactory) => 
            _playerStorage = storageFactory.GetStorage();

        public bool TryUseHealPotion(out float healAmount)
        {
            var item = _playerStorage.GetAllItems().FirstOrDefault(i => i.ItemType == ItemType.Potion);
            if (item == null)
            {
                healAmount = 0;
                return false;
            }

            _playerStorage.RemoveItem(item);
            healAmount = 100;
            return true;
        }
    }
}