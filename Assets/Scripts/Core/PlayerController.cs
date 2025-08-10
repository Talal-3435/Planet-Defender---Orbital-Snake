using System.Collections.Generic;
using Core.Input;
using UnityEngine;

namespace Core
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float speed;
        [SerializeField] private float distance;
        [SerializeField] private float segmentDistance;
        [SerializeField] private GameObject segmentPrefab;

        private Vector3 _angles;
        private Planet _planet;
        private InputManager _inputManager;
        private Vector2 _input;

        private readonly List<Transform> _segments = new();
        private readonly List<Vector3> _positionsHistory = new();

        private void Start()
        {
            _inputManager = ServiceProvider.Instance.GetService<InputManager>();
            _planet = ServiceProvider.Instance.GetService<Planet>();
            _inputManager.OnMovementChanged += input => { _input = input; };
            transform.position = transform.rotation * new Vector3(0, 0, -(_planet.diameter / 2 * distance)) +
                                 _planet.transform.position;
            for (int i = 0; i < 10; i++)
            {
                _segments.Add(Instantiate(segmentPrefab).transform);
            }
        }

        private void FixedUpdate()
        {
            transform.RotateAround(_planet.transform.position, transform.up * -_input.x, speed * Time.deltaTime);
            transform.RotateAround(_planet.transform.position, transform.right * _input.y, speed * Time.deltaTime);

            if (_input.magnitude == 0) return;
            // Record head position
            _positionsHistory.Insert(0, transform.position);


            // Move segments to follow head's path
            var spacingStep = segmentDistance / (speed * Time.deltaTime);
            for (var i = 0; i < _segments.Count; i++)
            {
                var index = Mathf.RoundToInt(spacingStep * (i + 1));
                if (index >= _positionsHistory.Count) continue;
                _segments[i].position = _positionsHistory[index];
                _segments[i].LookAt(_planet.transform.position);
            }

            // Trim history so it doesn't grow infinitely
            var maxHistory = Mathf.RoundToInt(spacingStep * (_segments.Count + 1));
            if (_positionsHistory.Count > maxHistory)
            {
                _positionsHistory.RemoveAt(_positionsHistory.Count - 1);
            }
        }
    }
}