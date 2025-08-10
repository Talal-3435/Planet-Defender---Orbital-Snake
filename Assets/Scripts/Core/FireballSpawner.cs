using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Core
{
    public class FireballSpawner : MonoBehaviour
    {
        [SerializeField] private float minDistance;
        [SerializeField] private float maxDistance;
        [SerializeField] private float lowerDelayLimit;
        [SerializeField] private float upperDelayLimit;
        [SerializeField] private Fireball[] fireballPrefabs;

        private IEnumerator _spawnLoop;
        private Planet _planet;

        public IObjectPool<IFireball> FireballPool { private set; get; }

        private void Start()
        {
            _planet = ServiceProvider.Instance.GetService<Planet>();
            _spawnLoop = SpawnFireballsLoop();
            FireballPool = new ObjectPool<IFireball>(SpawnFireball);
            StartCoroutine(_spawnLoop);
        }

        private IFireball SpawnFireball()
        {
            return Instantiate(fireballPrefabs[Random.Range(0, fireballPrefabs.Length)]);
        }

        private IEnumerator SpawnFireballsLoop()
        {
            while (true)
            {
                var position = _planet.transform.position +
                               Random.insideUnitSphere * _planet.diameter * Random.Range(minDistance, maxDistance);
                var fireball = FireballPool.Get();
                fireball.MoveToward(this, _planet, position);
                yield return new WaitForSeconds(Random.Range(lowerDelayLimit, upperDelayLimit));
            }
        }
    }
}