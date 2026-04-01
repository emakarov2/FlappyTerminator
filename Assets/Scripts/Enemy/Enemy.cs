using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : Bird, IReusable
{
    [SerializeField] private EnemyShooter _shooter;
    [SerializeField] private Collider2D _collider;

    private IEnemyPool _pool;

    public event Action Fraged;

    protected override void Awake()
    {
        base.Awake();
        if (_shooter == null) _shooter = GetComponent<EnemyShooter>();
        if (_collider == null) _collider = GetComponent<Collider2D>();
    }

    public void SetPool(IEnemyPool pool)
    {
        _pool = pool;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        if (_pool != null)
        {
            _pool.ReleaseEnemy(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    protected override void ProcessCollision(ICollidable collidable)
    {
        if (collidable is PlayerBullet)
        {
            Fraged?.Invoke();
            ReturnToPool();
        }
    }

    public void Reset()
    {
        _shooter?.Reset();
    }
}
