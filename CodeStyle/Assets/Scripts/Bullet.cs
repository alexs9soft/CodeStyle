using System;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] public float _speed;

    private Transform _targetPosition;
    private Rigidbody _rigidbody;

    public event Action<Bullet> DestroyBullet;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition.position, _speed * Time.deltaTime);
    }

    public void Initialize(Vector3 position, Transform targetPosition)
    {
        transform.position = position;
        _targetPosition = targetPosition;
    }

    public void SetDefaultSettings()
    {
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;

        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.linearVelocity = Vector3.zero;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent(out GameObject _))
        {
            DestroyBullet?.Invoke(this);
        }
    }


}
