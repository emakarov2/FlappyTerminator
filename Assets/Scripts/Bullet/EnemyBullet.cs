using UnityEngine;

public class EnemyBullet : Bullet
{
    protected override void Awake()
    {
        base.Awake();

        if (Rigidbody != null)
        {
            Rigidbody.gravityScale = 0f;
        }
    }

    public void Initialize()
    {
        Initialize(Vector2.left);
    }
}
