using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class entity  : MonoBehaviour

{
    [Header("Collision Info")]
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float groundCheckDistance;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected float wallCheckDistance;
    [SerializeField] protected LayerMask whatISGround;

    [Header("Knockback info")]
    [SerializeField] protected Vector2 knockbackDir;
    protected bool isKnockedBack;
    [SerializeField] protected float KnockBackDuration;

    
    [Header ("Attack Info")]
    public Transform attackCheck;
    public float attackCheckRadius;

    #region Component                 
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }

    public EntityFX fx { get; private set; }

    public CharacterStats stats { get; private set; }
    #endregion

    public int facingDir { get; private set; } = 1;
    protected bool facingRight = true;
    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        fx = GetComponent<EntityFX>();
        stats = GetComponent<CharacterStats>();

    }
    protected virtual void Start()
    {
       

    }
    protected virtual void Update()
    {

    }          

    public virtual void Damage()
    {

        fx.StartCoroutine("FlashFX");
        StartCoroutine("HitKnockBack");
      

    }

    protected virtual IEnumerator HitKnockBack()
    {
        isKnockedBack = true;
        rb.velocity = new Vector2(knockbackDir.x * -facingDir, knockbackDir.y);
        yield return new WaitForSeconds(KnockBackDuration);
        isKnockedBack = false;

    }

    #region Collision
    public virtual bool IsGroundDetected() => Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatISGround);
    public virtual bool ISWallDetected() => Physics2D.Raycast(wallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatISGround);
    protected virtual void OnDrawGizmos()
    {

        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckDistance));
        Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x + wallCheckDistance, wallCheck.position.y));
        Gizmos.DrawWireSphere(attackCheck.position, attackCheckRadius);


    }
    #endregion

    #region Flip
    public virtual void Flip()
    {
        facingDir *= -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }
    public void flipController(float _x)
    {
        if (_x > 0 && !facingRight)
        {
            Flip();
        }
        if (_x < 0 && facingRight)
        {
            Flip();
        }
    }
    #endregion

    #region Velocity

    public void Stop()
    {
        if (isKnockedBack)
        {
            return;
        }
        SetVelocity(0, 0);
    }

    public void SetVelocity(float xVelocity, float yVelocity)
    {
        if (isKnockedBack)
        {
            return;
        }
        rb.velocity = new Vector2(xVelocity, yVelocity);
        flipController(rb.velocity.x);
    }

    #endregion




}
