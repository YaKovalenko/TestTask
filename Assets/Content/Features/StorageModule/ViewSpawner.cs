using Content.Features.PrefabSpawner;
using Content.Features.StorageModule.Scripts;
using Global.Scripts.Generated;
using UnityEngine;
using Zenject;

namespace Content.Features.StorageModule
{
    [RequireComponent(typeof(Canvas))]
    public class ViewSpawner : MonoBehaviour
    {
        private IPrefabsFactory _prefabsFactory;
        private PlayerInventoryModel _playerInventoryModel;
        private PlayerHealthModel _playerHealthModel;
        private PlayerCurrencyModel _playerCurrencyModel;

        private PlayerStatsPresenter _playerStatsPresenter;
        private GameObject _playerStatsView;
        private ItemsConfiguration _itemConfiguration;

        [Inject]
        public void InjectDependencies(
            IPrefabsFactory prefabsFactory,
            PlayerInventoryModel playerInventoryModel,
            PlayerHealthModel playerHealthModel,
            PlayerCurrencyModel playerCurrencyModel, ItemsConfiguration itemConfiguration)
        {
            _prefabsFactory = prefabsFactory;
            _playerInventoryModel = playerInventoryModel;
            _playerHealthModel = playerHealthModel;
            _playerCurrencyModel = playerCurrencyModel;
            _itemConfiguration = itemConfiguration;
        }

        private void Start()
        {
            var canvas = FindObjectOfType<Canvas>();

            _playerStatsView = _prefabsFactory.Create(PrefabNames.PlayerStatsView);
            _playerStatsView.transform.SetParent(canvas.transform, false);

            var statsView = _playerStatsView.GetComponent<PlayerStatsView>();

            _playerStatsPresenter = new PlayerStatsPresenter(
                statsView,
                _playerInventoryModel,
                _playerHealthModel,
                _playerCurrencyModel,
                _itemConfiguration
            );
        }

        private void OnDestroy()
        {
            _playerStatsPresenter?.Dispose();
            if (_playerStatsView != null)
                Destroy(_playerStatsView);
        }
    }
}