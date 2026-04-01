using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _tapForce;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _rotationIncrement = 15f;
    [SerializeField] private float _maxRotationZ;
    [SerializeField] private float _minRotationZ;

    private Vector3 _startPosition;
    private Rigidbody2D _rigidbody2D;   
    private float _currentRotationZ; 

    private void Start()
    {
        _startPosition = transform.position;
        _rigidbody2D = GetComponent<Rigidbody2D>();

        Reset();
    }

    private void Update()
    {
        _currentRotationZ = Mathf.MoveTowards(_currentRotationZ, _minRotationZ, _rotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, _currentRotationZ);
    }

    public void Jump()
    {
        _currentRotationZ = Mathf.Min(_currentRotationZ + _rotationIncrement, _maxRotationZ);

        transform.rotation = Quaternion.Euler(0, 0, _currentRotationZ);

        _rigidbody2D.velocity = new Vector2(0, _tapForce);
    }

    public void Reset()
    {
        _currentRotationZ = 0;

        transform.position = _startPosition;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        _rigidbody2D.velocity = Vector2.zero;
    }
}
