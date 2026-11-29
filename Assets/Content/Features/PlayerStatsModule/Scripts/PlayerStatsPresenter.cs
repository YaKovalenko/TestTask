using System.Collections.Generic;
using System.Linq;
using Content.Features.StorageModule.Scripts;
using Core.InputModule;
using UnityEngine;

namespace Content.Features.PlayerStatsModule.Scripts
{
    public struct InventoryItemViewData
    {
        public string Name;
        public Sprite Icon;
        public int Count;
        public float Weight;
    }

    public class PlayerStatsPresenter
    {
        private readonly PlayerStatsView _view;
        private readonly PlayerInventoryModel _inventoryModel;
        private readonly PlayerHealthModel _healthModel;
        private readonly PlayerCurrencyModel _currencyModel;
        private readonly ItemsConfiguration _itemsConfig;
        
        private IInputListener _inputListener;

        public PlayerStatsPresenter(PlayerStatsView view, PlayerInventoryModel inventoryModel,
            PlayerHealthModel healthModel,
            PlayerCurrencyModel currencyModel, ItemsConfiguration itemsConfig, IInputListener inputListener)
        {
            _view = view;
            _inventoryModel = inventoryModel;
            _healthModel = healthModel;
            _currencyModel = currencyModel;
            _itemsConfig = itemsConfig;
            _inputListener = inputListener;

            SubscribeOnEvents();
            UpdateStatsView();
        }

        private void SubscribeOnEvents()
        {
            _inventoryModel.PlayerStorage.OnItemAdded += OnInventoryChanged;
            _inventoryModel.PlayerStorage.OnItemRemoved += OnInventoryChanged;

            _inputListener.OnHealPerformed += OnPotionUsedHandler;
            _view.OnPotionButtonClicked += OnPotionUsedHandler;
            _healthModel.OnHealthChanged += OnHealthChanged;
            _currencyModel.OnCoinsChanged += OnCoinsChanged;
        }

        public void UnsubscribeFromEvents()
        {
            _inventoryModel.PlayerStorage.OnItemAdded -= OnInventoryChanged;
            _inventoryModel.PlayerStorage.OnItemRemoved -= OnInventoryChanged;

            _inputListener.OnHealPerformed -= OnPotionUsedHandler;
            _view.OnPotionButtonClicked -= OnPotionUsedHandler;
            _healthModel.OnHealthChanged -= OnHealthChanged;
            _currencyModel.OnCoinsChanged -= OnCoinsChanged;
        }

        private void OnPotionUsedHandler()
        {
            if (_inventoryModel.TryUseHealPotion(out float healAmount))
            {
                _healthModel.Heal(healAmount);
                UpdateItemsView();
            }
        }

        private void OnInventoryChanged(Item item) => 
            UpdateItemsView();

        private void OnHealthChanged(float currentHealth, float maxHealth) 
            => UpdateHealthView();

        private void OnCoinsChanged(int coins) 
            => UpdateCoinsView();

        private void UpdateStatsView()
        {
            UpdateItemsView();
            UpdateHealthView();
            UpdateCoinsView();
        }

        private void UpdateItemsView()
        {
            var inventory = _inventoryModel.PlayerStorage.GetAllItems()
                .GroupBy(item => item.Name)
                .ToDictionary(
                    group => group.Key,
                    group => group.Count()
                );

            var viewData = new List<InventoryItemViewData>();
            foreach (var item in inventory)
            {
                var config = _itemsConfig.GetItemConfiguration(item.Key);
                viewData.Add(new InventoryItemViewData
                {
                    Icon = config.Icon,
                    Count = item.Value,
                    Name = item.Key,
                    Weight = config.Weight,
                });
            }

            _view.SetInventoryItems(viewData);
            SetInventoryWeight();
        }

        private void SetInventoryWeight() => 
            _view.SetInventoryWeight(_inventoryModel.PlayerStorage.CurrentWeight, _inventoryModel.PlayerStorage.MaxWeight);

        private void UpdateHealthView() => 
            _view.SetHealth(_healthModel.Health, _healthModel.MaxHealth);

        private void UpdateCoinsView() => 
            _view.SetCoins(_currencyModel.CoinsCurrency);
    }
}