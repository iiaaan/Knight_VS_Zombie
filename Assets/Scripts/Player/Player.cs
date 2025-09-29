using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Player : entity
{
    public bool IsBusy { get; private set; }
    [Header("Attack details")]
    public float[] attackMovement;
    public float counterAttackDuration;
   

    [Header("Move Info")]
    public float MoveSpeed = 8f;
    public float JumpForce = 12f;

    [Header("Dash Info")]
    public float DashSpeed = 25f;
    public float DashDuration = 0.3f;
    public float DashDirection { get; private set; }



    public SkillManager skill { get; private set; }




    #region States
    public PlayerStateMachine stateMachine { get; private set; } 
    public PlayerIdleState idleState { get; private set; }

    public PlayerMoveState moveState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerWallSlideState wallSlide { get; private set; }
    public PlayerWallJumpState wallJump { get; private set; }
    public PlayerPrimaryAttack primaryAttack { get; private set; }

    public PlayerCounterAttackState CounterAttack { get; private set; } 
    #endregion

    protected override void Awake()
    {
        base.Awake(); 
        stateMachine = new PlayerStateMachine();
        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        jumpState = new PlayerJumpState(this, stateMachine, "Jump");
        airState = new PlayerAirState(this, stateMachine, "Jump");
        dashState = new PlayerDashState(this, stateMachine, "Dash");
        wallSlide = new PlayerWallSlideState(this, stateMachine, "WallSlide");
        wallJump = new PlayerWallJumpState(this, stateMachine, "Jump");
        primaryAttack = new PlayerPrimaryAttack(this, stateMachine, "Attack");
        CounterAttack = new PlayerCounterAttackState(this, stateMachine, "CounterAttack");

    }


    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
        skill = SkillManager.instance;
        stateMachine.currentState.Update();
        CheckDashInput();  

    }

    public IEnumerator BusyFor(float _seconds)
    {
        IsBusy = true;

        yield return new WaitForSeconds(_seconds);

        IsBusy = false;

    }


    public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();
    public void CheckDashInput()
    {

        DashDirection = Input.GetAxisRaw("Horizontal");

        if (DashDirection == 0)
        {
            DashDirection = facingDir;
        }
        if (Input.GetKeyDown(KeyCode.LeftShift) && SkillManager.instance.dash.CanUseSkill())
        {
            stateMachine.ChangeState(dashState);
        }
    }
}
