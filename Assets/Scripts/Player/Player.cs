using System;
using UnityEngine;

[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(PlayerShooter))]
[RequireComponent(typeof(PlayerMover))]
public class Player : Bird
{
    [SerializeField] private ScoreCounter _counter;

    private InputReader _inputReader;
    private PlayerShooter _attacker;
    private PlayerMover _mover;
    
    public event Action GameOver;

    protected override void Awake()
    {
        base.Awake();
        _inputReader = GetComponent<InputReader>();
        _attacker = GetComponent<PlayerShooter>();
        _mover = GetComponent<PlayerMover>();
    }  

    private void FixedUpdate()
    {
        if (_inputReader.GetIsAttacking()) 
        {
        _attacker.Shoot();
        }

        if (_inputReader.GetIsJump())
        { 
        _mover.Jump();
        }
    }

    public void Reset()
    {
        _mover.Reset();
        _counter.Reset();
        _attacker.Reset();
        _inputReader.Reset();
    }

    protected override void ProcessCollision(ICollidable collidable)
    {        
        if (collidable is EnemyBullet)
        {
            Debug.Log("GAMEOVER");
            GameOver?.Invoke();
        }
    }
}
