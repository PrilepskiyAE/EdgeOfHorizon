using UnityEngine;

public abstract class State
{
    protected PlayerAnimationController Controller;
    protected State(PlayerAnimationController controller)
    {
        Controller = controller;
    }

    public abstract void Enter();
    public abstract void Exit();
    public abstract void Update();
}
public class IdleState : State
{
    public IdleState(PlayerAnimationController c) : base(c) { }
    public override void Enter() => Controller.SetIdle();
    public override void Exit() { }
    public override void Update() { }
}

public class RunState : State
{
    public RunState(PlayerAnimationController c) : base(c) { }
    public override void Enter() => Controller.SetRun();
    public override void Exit() { }
    public override void Update() { }
}

public class ShootState : State
{
    public ShootState(PlayerAnimationController c) : base(c) { }
    public override void Enter() => Controller.SetShoot();
    public override void Exit() { }
    public override void Update() { }
}

public class DeathState : State
{
    public DeathState(PlayerAnimationController c) : base(c) { }
    public override void Enter() => Controller.SetDeath();
    public override void Exit() { }
    public override void Update() { }
}
