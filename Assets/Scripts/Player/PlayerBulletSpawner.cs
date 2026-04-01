using UnityEngine;

public class PlayerBulletSpawner : BulletSpawner<PlayerBullet>
{
    public void ShootFrom(Vector2 position, Vector2 direction)
    {
        PlayerBullet bullet = Pool.Get();
        bullet.transform.position = position;
        bullet.Initialize(direction);   
    }
}