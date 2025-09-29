using UnityEngine;

public class PlayerDashState : PlayerState
{
    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {

    }

    public override void Enter()
    {
        base.Enter();

        player.skill.clone.CreateClone(player.transform);

        StateTimer = player.DashDuration;
       
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if(!player.IsGroundDetected() && player.ISWallDetected())
        {
            stateMachine.ChangeState(player.wallSlide);
        }
        if (StateTimer < 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
        player.SetVelocity(player.DashDirection * player.DashSpeed, 0);

    }
}
