using System;
using Core.Input;
using Game_Systems.ServiceLocator;
using UnityEngine;

namespace Core
{
    [DefaultExecutionOrder(-1)]
    public class ServiceProvider : ServiceScope
    {
        public static ServiceProvider Instance { get; private set; }

        [SerializeField] private GameplayManager gameplayManager;
        [SerializeField] private Planet planet;
        [SerializeField] private PlayerController player;
        [SerializeField] private CameraOrbit cameraOrbit;

        protected override void Config(IServiceLocator locator)
        {
            if (Instance) return;
            Instance = this;

            //Register dependencies
            locator.Register(new InputManager());
            locator.Register(planet);
            locator.Register(player);
            locator.Register(cameraOrbit);
            locator.Register(gameplayManager);
        }

        private void OnDestroy()
        {
            GetService<InputManager>().Destroy();
        }
    }
}