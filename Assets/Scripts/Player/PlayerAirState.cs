using UnityEngine;

public class PlayerAirState : PlayerState
{
    public PlayerAirState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {

    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (player.ISWallDetected())
        {
            stateMachine.ChangeState(player.wallSlide);
        }
        if (xInput != 0)
        {
            player.SetVelocity(player.MoveSpeed * 0.8f * xInput, player.rb.velocity.y);
        }
        if (player.rb.velocity.y == 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
