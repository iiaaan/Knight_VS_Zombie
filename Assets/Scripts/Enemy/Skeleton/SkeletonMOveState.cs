using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonMOveState : SkeletonGroundedState
{


    public SkeletonMOveState(Enemy _enemyBase, EnemyStateMachine _statemachine, string _animBoolName, EnemySkeleton enemy) : base(_enemyBase, _statemachine, _animBoolName, enemy)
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
        enemy.SetVelocity(enemy.moveSpeed * enemy.facingDir, enemy.rb.velocity.y);
        if(enemy.ISWallDetected() || !enemy.IsGroundDetected() )
        {
            enemy.Flip();
            stateMachine.changeState(enemy.idleState);
        }
    }                                      
}
