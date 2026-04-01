using UnityEngine;

[RequireComponent(typeof(BirdCollisionHandler))]
public abstract class Bird : MonoBehaviour
{
    private BirdCollisionHandler _collisionHandler;

    protected virtual void Awake()
    {
        _collisionHandler = GetComponent<BirdCollisionHandler>();
    }

    protected void OnEnable()
    {
        _collisionHandler.CollisionDetected += ProcessCollision;
    }

    protected void OnDisable()
    {
        _collisionHandler.CollisionDetected -= ProcessCollision;
    }

    protected abstract void ProcessCollision(ICollidable collidable);    
}
