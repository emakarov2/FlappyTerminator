public abstract class BulletSpawner<T> : Spawner<T>, IBulletPool where T : Bullet
{
    public void ReleaseBullet(Bullet bullet)
    {
        Pool.Release((T)bullet);
    }

    protected override T CreateObject()
    {
        T bullet = Instantiate(Prefab);
        bullet.SetPool(this);
        bullet.transform.SetParent(_container != null ? _container : transform);
        bullet.gameObject.SetActive(false);
     
        return bullet;
    }
}