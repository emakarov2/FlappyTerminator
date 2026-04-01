using UnityEngine;

public class PlayerBullet : Bullet
{
    [SerializeField] private float gravityScale = 1f;

    protected override void Awake()
    {
        base.Awake();

        if (Rigidbody != null)
        {
            Rigidbody.gravityScale = gravityScale;
        }
    }

    public override void Initialize(Vector2 direction)
    {
        base.Initialize(direction);
    }
}
