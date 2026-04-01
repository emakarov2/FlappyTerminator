using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private PlayerBulletSpawner _bulletSpawner;
    [SerializeField] private Transform firePoint;

    public void Shoot()
    {
        if (_bulletSpawner != null)
        {
            Vector2 direction = firePoint.right;
            _bulletSpawner.ShootFrom(firePoint.position, direction);
        }
    }

    public void Reset()
    {
        _bulletSpawner.Reset();
    }
}