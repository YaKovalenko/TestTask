using Content.Features.PrefabSpawner;
using Content.Features.PrefabSpawner.Scripts;
using Content.Global.Scripts.Generated;
using UnityEngine;
using Zenject;

namespace Content.Features.AIModule.Scripts.Entity
{
    public class ShopSpawner : MonoBehaviour
    {
        private IPrefabsFactory _prefabsFactory;

        [Inject]
        public void InjectDependencies(IPrefabsFactory prefabsFactory) =>
            _prefabsFactory = prefabsFactory;

        private void Start() =>
            _prefabsFactory.Create(Address.Prefabs.Pot, transform.position);

    }
}