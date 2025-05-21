
using System;
using Content.Features.AIModule.Scripts.Entity;
using Content.Features.StorageModule.Scripts;
using Content.Features.CameraModule;
using Content.Features.CameraModule.Scripts;
using Content.Features.InteractionModule;
using Content.Features.InteractionModule.Scripts;
using Content.Features.LootModule.Scripts;
using Content.Features.PlayerData.Scripts;
using Content.Features.PrefabSpawner;
using Content.Features.PrefabSpawner.Scripts;
using Core.RandomServiceModule.Scripts;
using UnityEngine;
using Zenject;

namespace Content.Features.GameBootstrapModule.Scripts.ProjectDI
{
    [CreateAssetMenu(menuName = "Configurations/GameBootstrap/" + nameof(GlobalSceneContextInstaller),
        fileName = nameof(GlobalSceneContextInstaller) + "_Default", order = 0)]
    public class GlobalSceneContextInstaller : ScriptableObjectInstaller<GlobalSceneContextInstaller>
    {
        [SerializeField] 
        private int _seed;
        
        public override void InstallBindings()
        {
            InstallRandomServiceWithSeed();

            PrefabSpawnerInstaller.Install(Container);
            PlayerDataInstaller.Install(Container);
            CameraInstaller.Install(Container);
            StorageModuleInstaller.Install(Container);
            InteractionSystemInstaller.Install(Container);
            AIInstaller.Install(Container);
            LootInstaller.Install(Container);
        }

        private void OnEnable()
        {
            if (_seed == 0)
                _seed = (int)DateTime.Now.Ticks;
        }

        private void OnDisable() => 
            _seed = 0;

        private void InstallRandomServiceWithSeed() =>
            Container.Bind<IRandomService>()
                .To<RandomService>()
                .AsSingle()
                .WithArguments(_seed);
    }
}