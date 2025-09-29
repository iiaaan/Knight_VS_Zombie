using UnityEngine;

public class PlayerPrimaryAttack : PlayerState
{

    private int comboCounter = 0;
    private float lastTimeAttacked;
    private float comboWindow = 2f;
    public PlayerPrimaryAttack(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {

    }

    public override void Enter()
    {
        base.Enter();

        xInput = 0; //we need this to fix bug on attack direction
        
        if (comboCounter > 2 || Time.time >=lastTimeAttacked + comboWindow)
        {
            comboCounter = 0;
        }

        float attackDir = player.facingDir;
        if (xInput != 0)
        {
            attackDir = xInput;
        }
       
        
        player.SetVelocity(player.attackMovement[comboCounter] * attackDir, player.rb.velocity.y);
        player.anim.SetInteger("comboCounter", comboCounter);
        StateTimer = 0.1f;
    }

    public override void Exit()
    {
        base.Exit();
        player.StartCoroutine("BusyFor", 0.15f);
        comboCounter++;
        lastTimeAttacked = Time.time;
       
        
    }

    public override void Update()
    {
        base.Update();
        if(triggerCalled)
        {
            stateMachine.ChangeState(player.idleState);
        }

        if (StateTimer < 0)
        {
            player.Stop();
        }
    }
}
