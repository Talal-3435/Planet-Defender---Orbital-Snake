using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Core
{
    public class Fireball : MonoBehaviour, IFireball
    {
        [SerializeField] private float minSize;
        [SerializeField] private float maxSize;
        [SerializeField] private float lowerSpeedLimit;
        [SerializeField] private float upperSpeedLimit;
        [SerializeField] private float force;

        private Rigidbody _rigidbody;
        private FireballSpawner _spawner;
        private Vector3 _direction;
        private float _maxSpeed;
        private CameraOrbit _cameraOrbit;
        private GameplayManager _gameplayManager;

        protected virtual void Start()
        {
            var size = Random.Range(minSize, maxSize);
            transform.localScale = new Vector3(size, size, size);
            _cameraOrbit = ServiceProvider.Instance.GetService<CameraOrbit>();
            _gameplayManager = ServiceProvider.Instance.GetService<GameplayManager>();
        }

        public void MoveToward(FireballSpawner spawner, Planet planet, Vector3 startPosition)
        {
            _rigidbody ??= GetComponent<Rigidbody>();
            _rigidbody.linearVelocity = Vector3.zero;
            transform.position = startPosition;
            transform.rotation = Quaternion.LookRotation(planet.transform.position - transform.position);
            _spawner = spawner;
            _direction = (planet.transform.position - transform.position).normalized;
            _maxSpeed = Random.Range(lowerSpeedLimit, upperSpeedLimit);
            gameObject.SetActive(true);
        }

        private void FixedUpdate()
        {
            _rigidbody.AddForce(_direction * (_rigidbody.mass * force));
            _rigidbody.linearVelocity = Vector3.ClampMagnitude(_rigidbody.linearVelocity, _maxSpeed);
        }

        private void OnCollisionEnter(Collision other)
        {
            gameObject.SetActive(false);
            if (other.collider.CompareTag("Planet"))
            {
                _cameraOrbit.StartShake(0.3f, 0.5f);
                _spawner.FireballPool.Release(this);
            }
            else if (other.collider.CompareTag("Player"))
            {
                _gameplayManager.UpdateScore(1);
                _spawner.FireballPool.Release(this);
            }
        }
    }
}