using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemySkeletonAnimationTriggers : MonoBehaviour
{
   Enemy enemy => GetComponentInParent<EnemySkeleton>();
   public void FinishTrigger()
    {
        enemy.AnimationFinishTrigger();
    }

    private void attackTriger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(enemy.attackCheck.position, enemy.attackCheckRadius);
        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Player>() != null)
            {
                hit.GetComponent<Player>().Damage();

            }
        }

    }

    private void OpenCounterWindow() => enemy.OpenCounterAttackWindow();
    private void CloseCounterWindow() => enemy.CloseCounterAttackWindow();
}
                     
