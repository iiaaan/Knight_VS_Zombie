using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonAttacking : EnemyState
{
    protected EnemySkeleton enemy;
    public SkeletonAttacking(Enemy _enemyBase, EnemyStateMachine _statemachine, string _animBoolName, EnemySkeleton enemy) : base(_enemyBase, _statemachine, _animBoolName)
    {
        this.enemy = enemy;


    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
        enemy.lastTimeAttack = Time.time;
    }

    public override void Update()
    {
        base.Update();
        enemy.Stop();
        if (TriggerCalled)
        {
            stateMachine.changeState(enemy.attsckState);
        }
    }
}
