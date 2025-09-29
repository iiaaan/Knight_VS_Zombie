using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyState   
{
    protected EnemyStateMachine stateMachine;
    protected Enemy enemyBase;

    protected bool TriggerCalled;
    private string animBoolName;
    protected float stateTimer;

    public EnemyState(Enemy _enemyBase, EnemyStateMachine _statemachine, string _animBoolName)
    {
        this.enemyBase = _enemyBase;
        this.stateMachine = _statemachine;
        this.animBoolName = _animBoolName;
    }

    public virtual void Enter()
    {
        enemyBase.anim.SetBool(animBoolName, true);
        TriggerCalled = false;

    }

    public virtual void Exit()
    {
        enemyBase.anim.SetBool(animBoolName, false);

    }

    public virtual void AnimationFinishtrigger()
    {
        TriggerCalled = true;
    }

    public virtual void Update()
    {
        stateTimer -= Time.deltaTime;

    }
}
