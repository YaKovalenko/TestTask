using Content.Features.StorageModule;
using Content.Features.StorageModule.Scripts;
using UnityEngine;
using Zenject;

namespace Content.Features.ShopModule.Scripts
{
    public class PotionShop : MonoBehaviour
    {
        [SerializeField] 
        private int potionPrice = 20;
        
        [SerializeField] 
        private ItemType potionType = ItemType.Potion;
        
        private PlayerCurrencyModel _playerCurrency;
        private PlayerInventoryModel _playerInventory;
        private IItemFactory _itemFactory;
        
        [Inject]
        public void InjectDependencies(PlayerCurrencyModel playerCurrency, PlayerInventoryModel playerInventory, IItemFactory itemFactory)
        {
            _playerCurrency = playerCurrency;
            _playerInventory = playerInventory;
            _itemFactory = itemFactory;
        }

        public void Interact()
        {
            Debug.Log("Potion Shop Interact");

            var potion = _itemFactory.GetItem(potionType);
            if (_playerCurrency.Coins <= potionPrice || !_playerInventory.Storage.CanAdd(potion))
                return;

            Debug.Log("Potion Shop Buy");
            _playerCurrency.SpendCoins(potionPrice);
            _playerInventory.Storage.AddItem(potion);
        }
    }
}