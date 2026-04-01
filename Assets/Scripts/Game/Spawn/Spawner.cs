using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public abstract class Spawner<T> : MonoBehaviour where T : MonoBehaviour, IReusable
{
    [Header("Контейнер")]
    [SerializeField] protected Transform _container;

    [Header("Префаб-образец")]
    [SerializeField] protected T Prefab;

    [Header("Настройки пула")]
    [SerializeField] protected int PoolCapacity = 25;
    [SerializeField] protected int PoolMaxSize = 200;

    [Header("Настройки спавна")]
    [SerializeField] protected float SpawnCooldown = 0.5f;
    [SerializeField] protected bool IsAutoSpawnEnabled = false;

    protected ObjectPool<T> Pool;
    protected Coroutine SpawnCoroutine;

    protected virtual void Awake()
    {
        Pool = new ObjectPool<T>(
            createFunc: CreateObject,
            actionOnGet: OnGetObject,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObject,
            collectionCheck: true,
            defaultCapacity: PoolCapacity,
            maxSize: PoolMaxSize
        );
    }

    protected virtual void OnEnable()
    {
        if (IsAutoSpawnEnabled)
        {
            SpawnCoroutine = StartCoroutine(SpawnRoutine());
        }
    }

    protected virtual void OnDisable()
    {
        if (SpawnCoroutine != null)
        {
            StopCoroutine(SpawnCoroutine);
            SpawnCoroutine = null;
        }
        Pool?.Clear();
    }

    public void Reset()
    {
        if (SpawnCoroutine != null)
        {
            StopCoroutine(SpawnCoroutine);
            SpawnCoroutine = null;
        }

        if (_container != null)
        {
            Transform[] allChildren = _container.GetComponentsInChildren<Transform>();
            foreach (Transform child in allChildren)
            {
                if (child != _container)
                    Destroy(child.gameObject);
            }
        }

        Pool = new ObjectPool<T>(
    createFunc: CreateObject,
    actionOnGet: OnGetObject,
    actionOnRelease: OnReleaseObject,
    actionOnDestroy: OnDestroyObject,
    collectionCheck: true,
    defaultCapacity: PoolCapacity,
    maxSize: PoolMaxSize
);
    }

    protected virtual void SetPosition(T element, Vector3 position)
    {
        element.transform.position = position;
    }

    protected abstract T CreateObject();

    protected virtual void OnGetObject(T element)
    {
        element.Reset();
        element.gameObject.SetActive(true);
    }

    protected virtual void OnReleaseObject(T element)
    {
        element.gameObject.SetActive(false);
    }

    protected virtual void OnDestroyObject(T element)
    {
        Destroy(element.gameObject);
    }

    protected IEnumerator SpawnRoutine()
    {
        var wait = new WaitForSeconds(SpawnCooldown);

        while (enabled)
        {
            yield return wait;
            
            Pool.Get();
        }
    }
}