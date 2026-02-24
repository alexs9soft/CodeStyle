using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody))]
public class BulletSpawner : MonoBehaviour
{
    [SerializeField] private Bullet _prefab;
    [SerializeField] private Transform _targetPosition;

    [SerializeField] private float _shootInterval;

    [SerializeField] private int _poolCapacity;
    [SerializeField] private int _poolMaxSize;

    private ObjectPool<Bullet> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Bullet>(
            createFunc: Create,
            actionOnGet: (obj) => OnGet(obj),
            actionOnRelease: (obj) => obj.gameObject.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
        );
    }

    void Start()
    {
        StartCoroutine(ShootTimer());
    }

    private Bullet Create()
    {
        Bullet bullet = Instantiate(_prefab);

        return bullet;
    }

    private void SpawnBullet()
    {
        Bullet bullet = _pool.Get();
    }

    private void OnGet(Bullet bullet)
    {
        bullet.Initialize(transform.position, _targetPosition);

        bullet.gameObject.SetActive(true);

        bullet.DestroyBullet += OnRelease;
    }

    private void OnRelease(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
        bullet.SetDefaultSettings();

        ReturnToPool(bullet);
    }

    private void ReturnToPool(Bullet bullet)
    {
        _pool.Release(bullet);

        bullet.DestroyBullet -= OnRelease;
    }

    private IEnumerator ShootTimer()
    {
        var wait = new WaitForSeconds(_shootInterval);

        while (enabled)
        {
            SpawnBullet();

            yield return wait;
        }
    }
}