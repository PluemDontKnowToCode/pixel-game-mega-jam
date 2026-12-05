using UnityEngine;
//Just a charactor who look forward only
public class Player : CharacterClass
{
    private static Player _instance;

    public static Player instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = GameObject.FindObjectOfType<Player>();
            }

            return _instance;
        }
    }
    [Header("Animator")]
    Animator anim;
    private string Bool_Walk = "IsWalking"; 
    private string Bool_Dead = "IsDead";
    private string Trigger_Attack = "IsAttacking";
    [Header("Physic")]
    Rigidbody2D rb;
    Collider2D col;
    [SerializeField] float knockbackForce = 10;
    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundLayer;
    
    public Transform rotatePoint;
    public enum State
    {
        IDLE,
        WALKING,
        SWORDPLANTED,
        AIRBORNE,
        DEATH
    }
    State currentState;
    
    public State CurrentState
    {
        get
        {
            return currentState;
        }
        set
        {
            currentState = value;
            Debug.Log($"Player Current State: {currentState}");
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();

        
        currentState = State.WALKING;

    }
    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }
    // Update is called once per frame
    void Update()
    {
        switch(CurrentState)
        {
            case State.WALKING:
                Move();
                break;
            case State.SWORDPLANTED:
                Rotate();
                break;
            case State.AIRBORNE:
                Airborne();
                break;
            case State.DEATH:
                Dead();
                break;
        }
            
    }
    void Airborne()
    {
        rb.AddRelativeForceX(1f * 100f, ForceMode2D.Force);
    }
    void Rotate()
    {
        rb.gravityScale = 0;
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;

        Vector3 direction = mousePosition - rotatePoint.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        rotatePoint.rotation = Quaternion.Euler(0,0, angle + 90);
    }
    void Move()
    {
        rb.gravityScale = 5f;
        rb.MovePosition(rb.position + new Vector2(1, 0) *Speed.CurrentStat * Time.fixedDeltaTime);
        anim.SetBool(Bool_Walk, true);
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }
    void Dead()
    {
        //Stop game
        Time.timeScale = 0;
        
        anim.SetBool(Bool_Dead, true);
        Sword.instance.gameObject.SetActive(false);
        //Show Game Over or something
        Debug.Log("Game Over");
    }
    public void Knockback(Transform source)
    {
        Vector2 knockbackDirection = (rb.position - (Vector2)source.position).normalized;
        knockbackDirection = new Vector2(knockbackDirection.x, 1.5f);
        Debug.Log("Player hit by enemy");
        rb.AddForce(knockbackDirection * knockbackForce * 1000, ForceMode2D.Force);
        Debug.DrawRay (transform.position, knockbackDirection, Color.red, 0f, true);

    }
    public void TakeDamage(float damage, Transform dealer)
    {
        base.TakeDamage(damage);
        
        Debug.Log($"Current HP: {Health.CurrentStat}");
        if(Health.CurrentStat > 0)
        {
            Knockback(dealer);
            anim.SetTrigger(Trigger_Attack);
        }
        else
        {
            CurrentState = State.DEATH;
           
        }
    }
}
