using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkeleton : Enemy
{

    #region states
    public SkeletonIdleState idleState { get; private set; }
    public SkeletonMOveState moveState { get; private set; }

    public SkeletonAttackState attsckState { get; private set; }
    public SkeletonAttacking attackingState { get; private set; }
    public SkeletonStunState stunState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        idleState = new SkeletonIdleState(this, stateMachine, "Idle", this);
        moveState = new SkeletonMOveState(this, stateMachine, "Walk", this);
        attsckState = new SkeletonAttackState(this, stateMachine, "Walk", this);
        attackingState = new SkeletonAttacking(this, stateMachine, "Attack", this);
        stunState = new SkeletonStunState(this, stateMachine, "Stunned", this);
        stateMachine.Initialize(idleState);

    }

    protected override void Start()
    {
        base.Start();
     

    }

    protected override void Update()
    {
        base.Update();
       
    }
    public override bool canBeStunned()
    {
        if (base.canBeStunned())
        {
            stateMachine.changeState(stunState);

            return true;
        }
        return false;
    }
}
