using System.Collections.Generic;
using Content.Global.Scripts.Generated;
using Core.SceneLoaderServiceModule.Scripts;

namespace Content.Features.GameFlowStateMachineModule.Scripts
{
    public class EnterDungeonFlowState : GameFlowStateBase
    {
        private readonly ISceneLoaderService _sceneLoaderService;

        public EnterDungeonFlowState(ISceneLoaderService sceneLoaderService) =>
            _sceneLoaderService = sceneLoaderService;

        public override void Enter()
        {
            List<string> enabledScenes = new()
            {
                SceneInBuild.GlobalScene,
                SceneInBuild.DungeonScene
            };

            _sceneLoaderService.LoadScenesAsync(enabledScenes, SceneInBuild.DungeonScene, true);
        }

        public override void Exit() { }
    }
}