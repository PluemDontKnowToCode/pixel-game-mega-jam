using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Sword : Singleton<Sword>
{
    public LayerMask groundLayer;
    public Transform groundCheck;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public bool isClicked = false;
    public bool ground;
    public Vector3 lockPos;
    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Debug.Log("Held");
            isClicked = !isClicked;
            lockPos = groundCheck.position;
        }

        if(isClicked && IsGrounded())
        {
            //Plant Sword On Ground
            Debug.Log("Touch Ground");
            Player.instance.CurrentState = Player.State.SWORDPLANTED;
            Player.instance.rotatePoint.position = lockPos;
            Player.instance.transform.parent = Player.instance.rotatePoint;
        }
        else if(isClicked && !IsGrounded())
        {
            //Attack
        }
        else if(!isClicked && Player.instance.CurrentState == Player.State.SWORDPLANTED)
        {
            Player.instance.CurrentState = Player.State.AIRBORNE;

        }
        else
        {
            Player.instance.transform.SetParent(null);
            Player.instance.CurrentState = Player.State.WALKING;
            Rotate();
        }
    }
    void Rotate()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;

        Vector3 direction = mousePosition - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0,0, angle + 90);
    }
    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.TryGetComponent<Enemy>(out Enemy enemy))
        {
            Debug.Log("Touch Enemy");
            if(Input.GetMouseButtonDown(0))
            {
                enemy.TakeDamage(Player.instance.Attack.CurrentStat);
            }
        }
       
    }
}