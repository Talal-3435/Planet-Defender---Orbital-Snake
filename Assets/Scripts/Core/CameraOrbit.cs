using UnityEngine;

namespace Core
{
    public class CameraOrbit : MonoBehaviour
    {
        [SerializeField] private float distance = 50;
        [SerializeField] private float speed = 1;

        private Vector3 _angles;
        private Transform _target;

        private float _duration;
        private float _magnitude;
        private float _curDuration;

        private void Start()
        {
            _target = ServiceProvider.Instance.GetService<PlayerController>().transform;
            Cursor.lockState = CursorLockMode.Locked;

            transform.position = transform.rotation * new Vector3(0, 0, -distance) + _target.position;
            transform.LookAt(_target.position);
        }

        private void LateUpdate()
        {
            transform.position = _target.rotation * new Vector3(0, 0, -distance) + _target.position;
            transform.rotation = _target.rotation;
            Shake();
        }

        public void StartShake(float magnitude, float duration)
        {
            _duration = duration;
            _magnitude = magnitude;
            _curDuration = 0;
        }

        private void Shake()
        {
            if (_curDuration > _duration) return;
            var shakeMagnitude = Random.insideUnitCircle * _magnitude;
            transform.position += (Vector3)shakeMagnitude;
            _curDuration += Time.deltaTime;
        }
    }
}