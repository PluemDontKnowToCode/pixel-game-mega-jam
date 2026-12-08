using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Sword : Singleton<Sword>
{
    public LayerMask groundLayer;
    public Transform groundCheck;
    
    [SerializeField] float plantedCooldown = 0f; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public bool isClicked = false;
    public bool ground;
    public Vector3 lockPos;
    Quaternion rotOffset = Quaternion.identity;
    void Update()
    {
        Player player = Player.instance;
        bool planted = player.CurrentState == Player.State.SWORDPLANTED;
        
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        AimAt(mousePosition);

        plantedCooldown +=  Time.deltaTime;

        if (Input.GetMouseButtonDown(1))
        {
            if (planted)
            {
                player.ReleaseSword();
            }
            else if (IsGrounded())
            {
                if(plantedCooldown > 2f)
                {
                    lockPos = groundCheck.position;
                    player.PlantSword(lockPos);
                    plantedCooldown = 0;
                }
            }
        }
        else if(Input.GetMouseButtonDown(0))
        {
            //Attack
        }

        
    }
    void AimAt(Vector3 target)
    {
        target.z = 0;

        Vector3 direction = target - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0,0, angle + 90);
    }
    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }


    public void Attack()
    {
        //check touch enemy
        //attack enemy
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