using UnityEngine;
//Just a charactor who look forward only
public class Player : MonoBehaviour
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
    enum State
    {
        IDLE,
        WALKING,
        SWORDPLANTED,
        AIRBORNE,
        DEATH

    }
    State currentState = State.IDLE;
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
        if(currentState == State.WALKING)
            Move();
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
