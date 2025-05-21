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

            Subscribe();
            UpdateAll();
        }

        private void Subscribe()
        {
            if (_inventoryModel.PlayerStorage is StandardStorage storage)
            {
                storage.OnItemAdded += OnInventoryChanged;
                storage.OnItemRemoved += OnInventoryChanged;
            }

            _inputListener.OnHealPerformed += OnPotionUsedHandler;
            _view.OnPotionButtonClicked += OnPotionUsedHandler;
            _healthModel.OnHealthChanged += OnHealthChanged;
            _currencyModel.OnCoinsChanged += OnCoinsChanged;
        }

        private void OnPotionUsedHandler()
        {
            if (_inventoryModel.TryUseHealPotion(out float healAmount))
            {
                _healthModel.Heal(healAmount);
                UpdateItems();
            }
        }

        private void OnInventoryChanged(Item obj) => UpdateItems();
        private void OnHealthChanged(float current, float max) => UpdateHP();
        private void OnCoinsChanged(int coins) => UpdateCoins();

        private void UpdateAll()
        {
            UpdateItems();
            UpdateHP();
            UpdateCoins();
        }

        private void UpdateItems()
        {
            var grouped = _inventoryModel.PlayerStorage.GetAllItems()
                .GroupBy(item => item.Name)
                .ToDictionary(
                    group => group.Key,
                    group => group.Count()
                );

            var viewData = new List<InventoryItemViewData>();
            foreach (var kvp in grouped)
            {
                var config = _itemsConfig.GetItemConfiguration(kvp.Key);
                viewData.Add(new InventoryItemViewData
                {
                    Icon = config.Icon,
                    Count = kvp.Value,
                    Name = kvp.Key,
                    Weight = config.Weight,
                });
            }

            _view.SetInventoryItems(viewData);
            SetInventoryWeight();
        }

        private void SetInventoryWeight()
        {
            if (_inventoryModel.PlayerStorage is StandardStorage storage)
            {
                var currentWeight = storage.CurrentWeight;
                var maxWeight = storage.MaxWeight;
                _view.SetInventoryWeight(currentWeight, maxWeight);
            }
        }

        private void UpdateHP() => 
            _view.SetHealth(_healthModel.Health, _healthModel.MaxHealth);

        private void UpdateCoins() => 
            _view.SetCoins(_currencyModel.CoinsCurrency);

        public void Dispose()
        {
            if (_inventoryModel.PlayerStorage is StandardStorage storage)
            {
                storage.OnItemAdded -= OnInventoryChanged;
                storage.OnItemRemoved -= OnInventoryChanged;
            }

            _inputListener.OnHealPerformed -= OnPotionUsedHandler;
            _view.OnPotionButtonClicked -= OnPotionUsedHandler;
            _healthModel.OnHealthChanged -= OnHealthChanged;
            _currencyModel.OnCoinsChanged -= OnCoinsChanged;
        }
    }
}