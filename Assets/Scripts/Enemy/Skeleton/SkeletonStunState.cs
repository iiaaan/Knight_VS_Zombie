using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonStunState : EnemyState
{
    protected EnemySkeleton enemy;
    public SkeletonStunState(Enemy _enemyBase, EnemyStateMachine _statemachine, string _animBoolName, EnemySkeleton enemy) : base(_enemyBase, _statemachine, _animBoolName)
    {
        this.enemy = enemy;


    }

    

    public override void Enter()
    {
        base.Enter();
        stateTimer = enemy.StunDuration;
        enemy.rb.velocity = new Vector2(-enemy.facingDir * enemy.StunDir.x, enemy.StunDir.y);
        enemy.fx.InvokeRepeating("RedColorBlink",0,.1f);
    }

    public override void Exit()
    {
        base.Exit();
        enemy.fx.Invoke("CancelRedBlink",0);
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer < 0)
        {
            stateMachine.changeState(enemy.idleState);
        }
    }
}
