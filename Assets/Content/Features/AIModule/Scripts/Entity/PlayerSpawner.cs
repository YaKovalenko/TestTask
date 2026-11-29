using Content.Features.DamageablesModule.Scripts;
using Content.Features.PlayerStatsModule.Scripts;
using Content.Features.PrefabSpawner.Scripts;
using Content.Features.StorageModule;
using Content.Global.Scripts.Generated;
using UnityEngine;
using Zenject;

namespace Content.Features.AIModule.Scripts.Entity
{
    public class PlayerSpawner : MonoBehaviour
    {
        private IPrefabsFactory _prefabsFactory;
        private PlayerEntityModel _playerEntityModel;
        private PlayerInventoryModel _playerInventoryModel;
        private PlayerHealthModel _playerHealthModel;

        [Inject]
        public void InjectDependencies(IPrefabsFactory prefabsFactory, PlayerEntityModel playerEntityModel,
            PlayerInventoryModel playerInventoryModel, PlayerHealthModel playerHealthModel)
        {
            _playerEntityModel = playerEntityModel;
            _prefabsFactory = prefabsFactory;
            _playerInventoryModel = playerInventoryModel;
            _playerHealthModel = playerHealthModel;
        }

        private void Start()
        {
            GameObject playerPrefab = _prefabsFactory.Create(Address.Prefabs.Player, transform.position);
            var damageable = playerPrefab.GetComponent<MonoDamageable>();
            damageable.SetHealth(_playerHealthModel.Health);
            playerPrefab.transform.position = transform.position;

            var monoEntity = playerPrefab.GetComponent<MonoEntity>();

            if (monoEntity != null)
                monoEntity.EntityContext.Storage = _playerInventoryModel.PlayerStorage;

            var playerEntity = playerPrefab.GetComponent<IEntity>();
            _playerEntityModel.PlayerEntity = playerEntity;

            _prefabsFactory.Create(Address.Prefabs.PlayerCamera);
        }
    }
}