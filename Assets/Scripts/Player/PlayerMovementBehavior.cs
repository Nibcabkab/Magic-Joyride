using UnityEngine;

public class PlayerMovementBehavior : MonoBehaviour
{
    [Header("Player Movement")]
    [SerializeField] private float _jetpackPower;
    [SerializeField] private float _gravity = -9.81f;
    [SerializeField] private JetpackBehavior _jetpackObject;

    [Header("Ground Check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private LayerMask _groundMask;
    [SerializeField] private float _groundCheckDistance;

    private Rigidbody2D _rb;
    private PlayerInput _input;
    
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _input = GetComponent<PlayerInput>();
        GameManager.GetInstance().resetEvent.AddListener(ResetPosition);
    }

    void FixedUpdate()
    {
        if (!GameManager.GetInstance().GamePauseCheck())
        {
            MovePlayer();
        }
    }

    private void MovePlayer()
    {
        if (_input.tapPressed)
        {
            Handheld.Vibrate();
            _rb.AddForceY(_jetpackPower, ForceMode2D.Force);
            _jetpackObject.EnableJetpack();
        }
        else
        {
            _rb.AddForceY(_gravity, ForceMode2D.Force);
            _jetpackObject.DisableJetpack();
        }
    }

    public void ResetPosition()
    {
        transform.position = Vector3.up;
    }
}
