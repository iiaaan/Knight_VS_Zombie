using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloneSkillController : MonoBehaviour
{

    [SerializeField] private float colorLoosingSpped;
    [SerializeField] private Transform attackCheck;
    [SerializeField] private float attackCheckRange;
    private Transform closeEnemy;

    private float CloneTimer;
    private SpriteRenderer SR;
    private Animator anim;
    private void Awake()
    {
        SR = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        CloneTimer -= Time.deltaTime;
        if (CloneTimer < 0)
        {
            SR.color = new Color(1, 1, 1, SR.color.a - (Time.deltaTime * colorLoosingSpped));

            if( SR.color.a <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    public void SetUpclone(Transform _newTransform, float _cloneDuration, bool _canAttack)
    {
        if (_canAttack)
        {
            anim.SetInteger("AttackNumber", Random.Range(1, 3));
        }

        transform.position = _newTransform.position;
        CloneTimer = _cloneDuration;

        FaceClosestTarget();
    }

    private void AnimationTrigger()
    {
        CloneTimer = -0.1f;
    }

    private void attackTriger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackCheck.position, attackCheckRange);
        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Enemy>().Damage();

            }
        }

    }

    private void FaceClosestTarget()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 25);
        float closestDistance = Mathf.Infinity;

        foreach(var hit in colliders)
        {
            if(hit.GetComponent<Enemy>() != null)
            {

                float distacnceToEnemy = Vector2.Distance(transform.position, hit.transform.position);
                if (distacnceToEnemy < closestDistance)
                {
                    closestDistance = distacnceToEnemy;
                    closeEnemy = hit.transform;
                }
            }

            if(closeEnemy != null)
            {
               if(transform.position.x > closeEnemy.position.x)
                {
                    transform.Rotate(0, 180, 0);
                } 
            }
        }
    }

}
