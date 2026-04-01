using System.Collections;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("Спавнер")]
    [SerializeField] private float _shootDelay = 1.0f;
    [SerializeField] private Transform _firePoint;

    private EnemyBulletSpawner _bulletSpawner;
    private Coroutine _shootCoroutine;

    private void OnEnable()
    {
        _shootCoroutine = StartCoroutine(ShootPerDelay());
    }

    private void OnDisable()
    {
        if (_shootCoroutine != null)
        {
            StopCoroutine(_shootCoroutine);
            _shootCoroutine = null;
        }
    }

    public void Reset()
    {
        if (_shootCoroutine != null)
        {
            StopCoroutine(_shootCoroutine);
            _shootCoroutine = null;
        }
    }

    public void SetBulletPool(EnemyBulletSpawner bulletSpawner)
    {
        _bulletSpawner = bulletSpawner;
    }

    private IEnumerator ShootPerDelay()
    {
        var delay = new WaitForSeconds(_shootDelay);

        yield return null;

        while (enabled)
        {
            Shoot();
            yield return delay;
        }
    }

    private void Shoot()
    {
        if (_bulletSpawner != null)
        {
            Vector2 shootPosition = _firePoint != null ? _firePoint.position : transform.position;
            _bulletSpawner.ShootFrom(shootPosition);
        }
    }
}
