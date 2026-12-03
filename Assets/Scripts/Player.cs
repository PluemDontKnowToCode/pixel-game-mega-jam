using UnityEngine;
//Just a charactor who look forward only
public class Player : Singleton<Player>
{
    [Header("Animator")]
    Animator anim;
    [SerializeField] private string Bool_Walk = "IsWalking"; 
    [SerializeField] private string Float_HP = "HP";
    Rigidbody2D rb;
    Collider2D col;

    Stat Health;
    Stat Speed;
    [SerializeField] float health;
    [SerializeField] float moveSpeed;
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
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();

        Health = new Stat(health);
        Speed = new Stat(moveSpeed);
        currentState = State.WALKING;

        anim.SetFloat(Float_HP, Health.CurrentStat);
    }
    
    // Update is called once per frame
    void Update()
    {
        switch(currentState)
        {
            case State.WALKING:
                Move();
                break;
            case State.SWORDPLANTED:
                Rotate();
                break;
        }
            
    }
    void Rotate()
    {

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;

        Vector3 direction = mousePosition - rotatePoint.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        rotatePoint.rotation = Quaternion.Euler(0,0, angle + 90);
    }
    void Move()
    {
        rb.MovePosition(rb.position + new Vector2(1, 0) * moveSpeed * Time.fixedDeltaTime);
        anim.SetBool(Bool_Walk, true);
    }
    void Dead()
    {
        currentState = State.DEATH;
        //Show Game Over or something
    }
    public void TakeDamage(float damage)
    {
        Health.UpdateStat(-1 * damage);
        anim.SetFloat(Float_HP, Health.CurrentStat);
        if(Health.CurrentStat == 0)
        {
            Dead();
        }
    }
}
