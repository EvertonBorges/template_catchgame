using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public Rigidbody2D _rigidbody;
    public SpriteRenderer _spriteRenderer;
    public Animator _animator;
    public float _speed;

    private bool _gameover = false;

    void Start()
    {

    }

    void Update()
    {
        if (!_gameover)
        {
            float horizontal = Input.GetAxis("Horizontal");

            _spriteRenderer.flipX = horizontal < 0f;
            _rigidbody.linearVelocityX = horizontal * _speed;

            _animator.SetBool("Run", Mathf.Abs(_rigidbody.linearVelocityX) >= 0.05f);
        }
    }

    public void GameOver()
    {
        _gameover = true;
        _rigidbody.linearVelocity = Vector2.zero;
    }
    
}
