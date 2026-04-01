using System.Collections;
using UnityEngine;

public abstract class Bullet : MonoBehaviour, IReusable, ICollidable
{
    private Coroutine _expirationCorutine;

    [SerializeField] protected float Speed = 10f;
    [SerializeField] protected float Lifetime = 5f;

    protected Rigidbody2D Rigidbody;
    protected Vector2 Direction;
    protected IBulletPool Pool;

    protected virtual void Awake()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
    }

    public void Reset()
    {
        if (_expirationCorutine != null)
        {
            StopCoroutine(_expirationCorutine);
        }

        _expirationCorutine = null;

        if (Rigidbody != null)
        {
            Rigidbody.velocity = Vector2.zero;
            Rigidbody.angularVelocity = 0f;
        }

        gameObject.SetActive(false);
    }

    public virtual void Initialize(Vector2 direction)
    {
        Direction = direction.normalized;

        if (Rigidbody != null)
        {
            Rigidbody.velocity = Direction * Speed;
        }

        gameObject.SetActive(true);

        _expirationCorutine = StartCoroutine(LifeTimer());
    }

    private IEnumerator LifeTimer()
    {
        yield return new WaitForSeconds(Lifetime);
        ReturnToPool();
    }

    public void SetPool(IBulletPool bulletPool)
    {
        Pool = bulletPool;
    }

    protected virtual void ReturnToPool()
    {
        if (_expirationCorutine != null)
        {
            StopCoroutine(_expirationCorutine);
        }

        _expirationCorutine = null;

        if (Pool != null)
        {
            Pool.ReleaseBullet(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        ReturnToPool();
    }
}
