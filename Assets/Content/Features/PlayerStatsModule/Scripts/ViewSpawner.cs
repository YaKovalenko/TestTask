using Content.Features.PrefabSpawner.Scripts;
using Content.Features.StorageModule.Scripts;
using Content.Global.Scripts.Generated;
using Core.InputModule;
using UnityEngine;
using Zenject;

namespace Content.Features.StorageModule
{
    public class ViewSpawner : MonoBehaviour
    {
        private IPrefabsFactory _prefabsFactory;
        private PlayerInventoryModel _playerInventoryModel;
        private PlayerHealthModel _playerHealthModel;
        private PlayerCurrencyModel _playerCurrencyModel;

        private PlayerStatsPresenter _playerStatsPresenter;
        private PlayerStatsView _playerStatsView;
        private ItemsConfiguration _itemConfiguration;
        private IInputListener _inputListener;

        [Inject]
        public void InjectDependencies(IPrefabsFactory prefabsFactory, PlayerInventoryModel playerInventoryModel,
            PlayerHealthModel playerHealthModel, PlayerCurrencyModel playerCurrencyModel, ItemsConfiguration itemConfiguration,
            IInputListener inputListener)
        {
            _prefabsFactory = prefabsFactory;
            _playerInventoryModel = playerInventoryModel;
            _playerHealthModel = playerHealthModel;
            _playerCurrencyModel = playerCurrencyModel;
            _itemConfiguration = itemConfiguration;
            _inputListener = inputListener;
        }

        private void Start()
        {
            _playerStatsView = _prefabsFactory.Create(PrefabNames.PlayerStatsView).GetComponent<PlayerStatsView>();
            //var statsView = _playerStatsView.GetComponent<PlayerStatsView>();

            _playerStatsPresenter = new PlayerStatsPresenter(
                _playerStatsView,
                _playerInventoryModel,
                _playerHealthModel,
                _playerCurrencyModel,
                _itemConfiguration, _inputListener
            );
        }

        private void OnDestroy()
        {
            _playerStatsPresenter.Dispose();
        }
    }
}