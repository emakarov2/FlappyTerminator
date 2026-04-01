using UnityEngine;

public class EnemyBulletSpawner : BulletSpawner<EnemyBullet>
{
    public void ShootFrom(Vector2 position)
    {
        EnemyBullet bullet = Pool.Get();
        bullet.transform.position = position;
        bullet.Initialize(); 
    }
}