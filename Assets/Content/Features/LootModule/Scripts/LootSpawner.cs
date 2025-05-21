using System.Collections.Generic;
using Content.Features.StorageModule.Scripts;
using Core.RandomServiceModule.Scripts;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Content.Features.LootModule.Scripts
{
    public class LootSpawner : MonoBehaviour
    {
        [SerializeField] 
        private List<Loot> _lootToSpawn;

        private DiContainer _diContainer;
        private ItemsConfiguration _itemsConfiguration;
        private IRandomService _randomService;

        [Inject]
        public void InjectDependencies(DiContainer diContainer, ItemsConfiguration itemsConfiguration, 
            IRandomService randomService)
        {
            _itemsConfiguration = itemsConfiguration;
            _diContainer = diContainer;
            _randomService = randomService;
        }

        public void SpawnLoot()
        {
            foreach (var loot in _lootToSpawn)
            {
                var value = loot.GetItemsInLoot();
                var dropChance = _itemsConfiguration.GetItemConfiguration(value[0]).DropChance;
                if (_randomService.GetRandomFloatValueFromZeroToOne() <= dropChance)
                {
                    _diContainer.InstantiatePrefab(loot.gameObject, transform.position, Quaternion.identity, null);
                }
            }
        }
    }
}