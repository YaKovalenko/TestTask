using Content.Features.AIModule.Scripts.Entity;
using Content.Features.PrefabSpawner;
using Content.Features.StorageModule;
using Global.Scripts.Generated;
using UnityEngine;
using Zenject;

namespace Content.Features.LootModule.Scripts
{
    public class PlayerSpawner : MonoBehaviour
    {
        private IPrefabsFactory _prefabsFactory;
        private PlayerEntityModel _playerEntityModel;
        private PlayerInventoryModel _playerInventoryModel;

        [Inject]
        public void InjectDependencies(IPrefabsFactory prefabsFactory, PlayerEntityModel playerEntityModel,
            PlayerInventoryModel playerInventoryModel)
        {
            _playerEntityModel = playerEntityModel;
            _prefabsFactory = prefabsFactory;
            _playerInventoryModel = playerInventoryModel;
        }

        private void Start()
        {
            GameObject playerPrefab = _prefabsFactory.Create(Address.Prefabs.Player, transform.position);
            playerPrefab.transform.position = transform.position;

            var monoEntity = playerPrefab.GetComponent<MonoEntity>();
            
            if (monoEntity != null) 
                monoEntity.EntityContext.Storage = _playerInventoryModel.Storage;

            var playerEntity = playerPrefab.GetComponent<IEntity>();
            _playerEntityModel.PlayerEntity = playerEntity;

            _prefabsFactory.Create(Address.Prefabs.PlayerCamera);
        }
    }
}