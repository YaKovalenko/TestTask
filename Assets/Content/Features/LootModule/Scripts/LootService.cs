using Content.Features.StorageModule.Scripts;
using UnityEngine;

namespace Content.Features.LootModule.Scripts
{
    public class LootService : ILootService
    {
        private IItemFactory _itemFactory;

        public LootService(IItemFactory itemFactory) =>
            _itemFactory = itemFactory;

        public void CollectLoot(Loot loot, IStorage storage)
        {
            foreach (ItemType itemType in loot.GetItemsInLoot())
            {
                var item = _itemFactory.GetItem(itemType);
                
                if(storage.CanAdd(item))
                {
                    Debug.Log($"Pick up: {itemType}");     
                    storage.AddItem(item);
                }
                else Debug.Log($"Not enough space to pick up: {itemType}");                
            } 
            
        }

        public bool IsLootCollected(Loot loot, IStorage storage)
        {
            foreach (ItemType itemType in loot.GetItemsInLoot())
            {
                var item = _itemFactory.GetItem(itemType);

                if (storage.CanAdd(item))
                {
                    return true;
                }
            } 
            Debug.Log($"Not enough space to pick up");     
            return false;
        }
    }
}