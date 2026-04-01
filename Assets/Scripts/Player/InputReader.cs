using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const string Horizontal = nameof(Horizontal);

    private bool _isJump;
    
    private bool _isAttacking;
        
    public bool IsAttacking => _isAttacking;
    
    public float Direction { get; private set; }

    private void Update()
    {     
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _isJump = true;
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            _isAttacking = true;
        }
    }

    public bool GetIsAttacking() => GetBoolAsTrigger(ref _isAttacking);
      
    public bool GetIsJump() => GetBoolAsTrigger(ref _isJump);

    public void Reset()
    {
        _isAttacking = false;
        _isJump = false;
    }

    private bool GetBoolAsTrigger(ref bool value)
    {
        bool localValue = value;
        value = false;
        return localValue;
    }
}