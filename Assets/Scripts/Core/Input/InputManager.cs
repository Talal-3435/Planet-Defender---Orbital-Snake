using System;
using UnityEngine;

namespace Core.Input
{
    public class InputManager
    {
        private readonly GameInput _gameInput;

        public event Action<Vector2> OnMousePositionChanged;
        public event Action<Vector2> OnMovementChanged;

        public InputManager()
        {
            _gameInput = new GameInput();
            _gameInput.Enable();

            _gameInput.Player.MousePosition.performed +=
                (context) => OnMousePositionChanged?.Invoke(context.ReadValue<Vector2>());

            _gameInput.Player.Movement.performed += context => OnMovementChanged?.Invoke(context.ReadValue<Vector2>());
            _gameInput.Player.Movement.canceled += context => OnMovementChanged?.Invoke(Vector3.zero);
        }

        public void Destroy() => _gameInput.Disable();
    }
}