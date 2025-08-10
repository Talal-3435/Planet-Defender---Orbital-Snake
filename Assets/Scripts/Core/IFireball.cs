using UnityEngine;

namespace Core
{
    public interface IFireball
    {
        void MoveToward(FireballSpawner spawner, Planet planet, Vector3 startPosition);
    }
}