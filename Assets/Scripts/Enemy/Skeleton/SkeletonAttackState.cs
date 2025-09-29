using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonAttackState : EnemyState
{
    private Transform player;
    private EnemySkeleton enemy;
    private int moveDir;
    public SkeletonAttackState(Enemy _enemyBase, EnemyStateMachine _statemachine, string _animBoolName, EnemySkeleton _enemy) : base(_enemyBase, _statemachine, _animBoolName)
    {
        enemy = _enemy;


    }
    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
       
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (enemy.IsPlayerDetected())
        {
            stateTimer = enemy.Battletime;
            if (enemy.IsPlayerDetected().distance < enemy.attackDistance)
            {
                if (Time.time > enemy.lastTimeAttack + enemy.attackCD)
                {
                    stateMachine.changeState(enemy.attackingState);

                }
                else
                {
                    enemy.Stop();
                    return;
                }

            }
        }
        else
        {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemy.transform.position) > 9)
            {
                stateMachine.changeState(enemy.idleState);
            }
        }


        if (player.position.x > enemy.transform.position.x)
        {
            moveDir = 1;
        }
        else if (player.position.x< enemy.transform.position.x)
        {
            moveDir = -1;
        }
        enemy.SetVelocity(enemy.moveSpeed * moveDir, enemy.rb.velocity.y);
    }

    
}
