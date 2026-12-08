using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    [SerializeField] float minRadius = 0.5f;
    [SerializeField] float maxReach = 6f;

    [Header("Swing physics")]
    [SerializeField] float damping = 0.15f;
    [SerializeField] float inputAngularAccel = 6f;
    [SerializeField] float maxAngularSpeed = 15f;
    [SerializeField] float releaseBoost = 1f;
    [SerializeField, Range(0f, 1f)] float bounce = 0.3f;
    [SerializeField] float minAirTime = 0.15f;
    [Header("Body rotation")]
    [SerializeField] float uprightSpeed = 360f;
    [SerializeField] bool mouseSwing = true;
    [SerializeField] float mouseSpring = 20f;
    [SerializeField] float mouseDamping = 3f;
    [SerializeField] float maxMouseAccel = 20f;
    Vector2 pivot;
    Vector2 rVec;
    float radius;
    float omega;
    float inputDir;
    float airTime;
    float plantRotZ;
    float swungAngle;
    public enum State
    {
        IDLE,
        WALKING,
        SWORDPLANTED,
        AIRBORNE,
        DEATH
    }
    State currentState;
    Vector2 mouseWorld;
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
        if (Camera.main != null)
            mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        switch(CurrentState)
        {
            case State.AIRBORNE:
                airTime += Time.deltaTime;
                if (airTime > minAirTime && IsGrounded())
                    CurrentState = State.WALKING;
                break;
            case State.DEATH:
                Dead();
                break;
        }
            
    }
    void FixedUpdate()
    {
        switch(CurrentState)
        {
            case State.WALKING:
                Move();
                break;
            case State.SWORDPLANTED:
                Swing();
                break;
            case State.AIRBORNE:
                rb.MoveRotation(Mathf.MoveTowardsAngle(rb.rotation, 0f, uprightSpeed * Time.fixedDeltaTime));
                break;
        }
    }
    void Swing()
    {
        float dt = Time.fixedDeltaTime;
        rb.gravityScale = 0f;
        Vector2 g = Physics2D.gravity * 5f;
        float alpha = (rVec.x * g.y - rVec.y * g.x) / (radius * radius);

        alpha += -inputDir * inputAngularAccel;
        if (mouseSwing)
        {
            Vector2 toMouse = mouseWorld - pivot;
            if (toMouse.sqrMagnitude > 0.04f)
            {
                float diff = Vector2.SignedAngle(rVec, toMouse) * Mathf.Deg2Rad;
                float pull = Mathf.Clamp(mouseSpring * diff - mouseDamping * omega, -maxMouseAccel, maxMouseAccel);
                alpha += pull;
            }
        }
        omega += alpha * dt;
        omega *= 1f / (1f + damping * dt);
        omega = Mathf.Clamp(omega, -maxAngularSpeed, maxAngularSpeed);

        float a = omega * dt;
        float cos = Mathf.Cos(a), sin = Mathf.Sin(a);
        Vector2 newR = new Vector2(
            rVec.x * cos - rVec.y * sin,
            rVec.x * sin + rVec.y * cos)
            .normalized * radius;

        if (Physics2D.Linecast(pivot + rVec, pivot + newR, groundLayer))
        {
            omega = -omega * bounce;
        }
        else
        {
            rVec = newR;
            rb.MovePosition(pivot + rVec);
            swungAngle += a;
        }
        rb.MoveRotation(plantRotZ + swungAngle * Mathf.Rad2Deg);
    }
    public bool PlantSword(Vector2 pivotPoint)
    {
        if (CurrentState == State.DEATH || CurrentState == State.SWORDPLANTED) return false;

        Vector2 r = rb.position - pivotPoint;
        float dist = r.magnitude;
        if (dist < minRadius || dist > maxReach) return false;

        pivot = pivotPoint;
        rVec = r;
        radius = dist;
        plantRotZ = rb.rotation;
        swungAngle = 0f;    

        Vector2 v = CurrentState == State.WALKING
            ? new Vector2(Speed.CurrentStat, 0f)
            : rb.linearVelocity;

        omega = (rVec.x * v.y - rVec.y * v.x) / (radius * radius);
        omega = Mathf.Clamp(omega, -maxAngularSpeed, maxAngularSpeed);

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        CurrentState = State.SWORDPLANTED;
        return true;
    }
    public void ReleaseSword()
    {
        if (CurrentState != State.SWORDPLANTED) return;

        Vector2 v = omega * new Vector2(-rVec.y, rVec.x) * releaseBoost;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 5f;
        rb.linearVelocity = v;

        airTime = 0f;
        CurrentState = State.AIRBORNE;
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
        
        anim.SetBool(Bool_Dead, true);
        Sword.instance.gameObject.SetActive(false);
        //Show Game Over or something
        Debug.Log("Game Over");
        
        //Stop game
        StartCoroutine(ToLoseScene());
    }
    IEnumerator ToLoseScene()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(3);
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
