using UnityEngine;

public class EnemySpawner : Spawner<Enemy>, IEnemyPool
{
    [SerializeField] EnemyBulletSpawner _bulletPool;
    [SerializeField] ScoreCounter _scoreCounter;

    [Header("Границы высот спавна")]
    [SerializeField] private float _lowerBound = -5f;
    [SerializeField] private float _upperBound = 5f;

    public void StartAutoSpawn()
    {
        if (IsAutoSpawnEnabled && gameObject.activeInHierarchy && SpawnCoroutine == null)
        {
            SpawnCoroutine = StartCoroutine(SpawnRoutine());
        }
    }

    public void ReleaseEnemy(Enemy enemy)
    {
        Pool.Release(enemy);
    }

    protected override void OnGetObject(Enemy element)
    {
        Vector3 spawnPosition = CalculateSpawnPosition();

        element.Reset();
        element.Fraged += OnFraged;

        if (element.TryGetComponent<EnemyShooter>(out EnemyShooter shooter))
        {
            shooter.SetBulletPool(_bulletPool);
        }

        SetPosition(element, spawnPosition);

        element.gameObject.SetActive(true);
    }

    protected override void OnReleaseObject(Enemy element)
    {
        element.Fraged -= OnFraged;
        base.OnReleaseObject(element);
    }

    protected override Enemy CreateObject()
    {
        Enemy enemy = Instantiate(Prefab);
        enemy.SetPool(this);
        enemy.transform.SetParent(_container != null ? _container : transform);
        enemy.gameObject.SetActive(false);

        return enemy;
    }

    private Vector3 CalculateSpawnPosition()
    {
        float y = Random.Range(_lowerBound, _upperBound);
        float x = transform.position.x;
        float z = transform.position.z;

        return new Vector3(x, y, z);
    }

    private void OnFraged()
    {
        _scoreCounter.Add();
    }
}