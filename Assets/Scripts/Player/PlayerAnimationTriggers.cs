using UnityEngine;     



public class PlayerAnimationTriggers : MonoBehaviour
{
    Player Player => GetComponentInParent<Player>();
    

    private void AnimationTrigger()
    {
        Player.AnimationTrigger();
    }

    private void attackTriger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(Player.attackCheck.position, Player.attackCheckRadius);
        foreach (var hit in colliders)
        {
             if (hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Enemy>().Damage();

            }
        }
       
    }

}
                                             