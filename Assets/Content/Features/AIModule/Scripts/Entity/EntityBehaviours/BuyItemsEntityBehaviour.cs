using System;
using Content.Features.PlayerStatsModule.Scripts;
using Content.Features.ShopModule.Scripts;
using Content.Features.StorageModule;
using TMPro;
using UnityEngine;
using Zenject;

namespace Content.Features.AIModule.Scripts.Entity.EntityBehaviours
{
    public class BuyItemsEntityBehaviour : IEntityBehaviour
    {
        private EntityContext _entityContext;
        private PotionShop _potionShop;

        private PlayerCurrencyModel _playerCurrencyModel;

        [Inject]
        public void InjectDependencies(PlayerCurrencyModel playerCurrencyModel)
        {
            _playerCurrencyModel = playerCurrencyModel;
        }

        public event Action OnBehaviorEnd;

        public void InitContext(EntityContext entityContext) =>
            _entityContext = entityContext;

        public void SetSeller(PotionShop potionShop)
        {
            _potionShop = potionShop;
        }

        public void Start() =>
            _entityContext.NavMeshAgent.speed = _entityContext.EntityData.Speed;

        public void Process()
        {
            if (IsNearTheTarget())
                BuyItems();
            else
                MoveToTarget();
        }

        public void Stop()
        {
        }

        private void MoveToTarget() =>
            _entityContext.NavMeshAgent.SetDestination(_potionShop.transform.position);

        private void StopMoving() =>
            _entityContext.NavMeshAgent.ResetPath();

        private bool IsNearTheTarget() =>
            Vector3.Distance(_entityContext.EntityDamageable.Position, _potionShop.transform.position) <=
            _entityContext.EntityData.InteractDistance;

        private void BuyItems()
        {
            _potionShop.Interact();
            StopMoving();
            OnBehaviorEnd?.Invoke();
        }
    }
}