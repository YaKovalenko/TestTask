using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Content.Features.StorageModule
{
    public class PlayerStatsView : MonoBehaviour
    {
        [SerializeField] private Image _health;
        [SerializeField] private TextMeshProUGUI _inventoryWeightText;
        [SerializeField] private TextMeshProUGUI _coinsText;
        
        [SerializeField] private Transform _container;
        [SerializeField] private InventoryItemView _itemPrefab;

        private readonly List<InventoryItemView> _activeItems = new();
        
        [SerializeField] private Button _healPotionButton;
        
        public event Action OnPotionButtonClicked;


        private void Awake()
        {
            _healPotionButton.onClick.AddListener(OnPotionHealHandler);
        }
        
        private void OnDestroy()
        {
            _healPotionButton.onClick.RemoveListener(OnPotionHealHandler);
        }

        private void OnPotionHealHandler()
        {
            OnPotionButtonClicked?.Invoke();
        }

        public void SetInventoryItems(List<InventoryItemViewData> items)
        {
            foreach (var view in _activeItems)
                Destroy(view.gameObject);
            _activeItems.Clear();

            foreach (var data in items)
            {
                var view = Instantiate(_itemPrefab, _container);
                view.SetData(data.Icon, data.Count, data.Weight);
                _activeItems.Add(view);
            }
        }
        
        public void SetInventoryWeight(float current, float max)
        {
            _inventoryWeightText.text = $"{current:0.##} / {max:0.##} кг";
        }
        
        public void SetHealth(float current, float max)
        {
            _health.fillAmount = max > 0 ? Mathf.Clamp01(current / max) : 0f;
        }

        public void SetItemsCount(int count)
        {
            _inventoryWeightText.text = $"Items: {count}";
        }

        public void SetCoins(int count)
        {
            _coinsText.text = $"Coins: {count}";
        }
    }
}