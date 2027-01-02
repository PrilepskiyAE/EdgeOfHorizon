using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    private Animator _animator;
    private State _currentState;

    private State _idleState;
    private State _runState;
    private State _shootState;
    private State _deathState;

    
    public bool IsMoving { get; set; }
    public bool IsShooting { get; set; }
    public bool IsDead { get; set; }

    private void Awake()
    {
        _animator = GetComponent<Animator>();

        _idleState = new IdleState(this);
        _runState = new RunState(this);
        _shootState = new ShootState(this);
        _deathState = new DeathState(this);

        _currentState = _idleState;
    }

    private void Update()
    {
        UpdateState();
        _currentState.Update();
    }

    private void UpdateState()
    {
        if (IsDead)
        {
            ChangeState(_deathState);
            return;
        }

        if (IsShooting)
        {
            ChangeState(_shootState);
            return;
        }

        if (IsMoving)
        {
            ChangeState(_runState);
        }
        else
        {
            ChangeState(_idleState);
        }
    }

    private void ChangeState(State newState)
    {
        if (_currentState == newState) return;

        _currentState.Exit();
        _currentState = newState;
        _currentState.Enter();
    }

    public void SetIdle()
    {
        _animator.SetBool("IsMoving", false);
        _animator.SetBool("IsShooting", false);
    }

    public void SetRun()
    {
        _animator.SetBool("IsMoving", true);
    }

    public void SetShoot()
    {
       // _animator.SetTrigger("Shoot");
    }

    public void SetDeath()
    {
        _animator.SetTrigger("Die");
    }
}
