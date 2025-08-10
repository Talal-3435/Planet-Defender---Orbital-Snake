using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Core
{
    public class Planet : MonoBehaviour
    {
        [SerializeField] private float speed;

        [FormerlySerializedAs("radius")] public float diameter;
        public float mass;

        private Rigidbody _rigidbody;
        private Vector3 _rotationAxis;

        private void Start()
        {
            _rotationAxis = Random.insideUnitSphere;
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.mass = mass;
            transform.localScale = new Vector3(diameter, diameter, diameter);
        }

        private void FixedUpdate()
        {
            _rigidbody.AddTorque(_rotationAxis * (mass * speed));
        }
    }
}