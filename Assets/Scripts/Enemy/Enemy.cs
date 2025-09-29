using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : entity
{
    [SerializeField]protected LayerMask whatIsPlayer;
    public EnemyStateMachine stateMachine { get; private set; }
    [Header ("Move Info")]
    public float moveSpeed;
    public float idleTime;
    public float Battletime;

    [Header("Attack info")]
    public float attackDistance;
    public float attackCD = 5f;
    public float lastTimeAttack;

    [Header("Stun Info")]
    public float StunDuration;
    public Vector2 StunDir;
    public bool canBeStun;
    [SerializeField] protected GameObject CounterImage;
    


    protected override void Awake()
    {
        base.Awake();
        stateMachine = new EnemyStateMachine();
    }

    protected override void Update()
    {
        base.Update();
        stateMachine.currentState.Update();
        
        
    }

    public virtual void OpenCounterAttackWindow()
    {
        canBeStun = true;
        CounterImage.SetActive(true);

    }

    public virtual void CloseCounterAttackWindow()
    {
        canBeStun = false;
        CounterImage.SetActive(false);
    }

    public virtual bool canBeStunned()
    {
        if (canBeStun)
        {
            CloseCounterAttackWindow();
            return true;
        }

        return false;
    }



    public virtual void AnimationFinishTrigger() => stateMachine.currentState.AnimationFinishtrigger();
    public virtual RaycastHit2D IsPlayerDetected() => Physics2D.Raycast(wallCheck.position, Vector2.right * facingDir, 50, whatIsPlayer);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + attackDistance * facingDir, transform.position.y));
    }

}
