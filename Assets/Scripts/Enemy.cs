using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Enemy : CharacterClass
{
    public bool isActivate = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Awake();
    }

    // Update is called once per frame
    void Update()
    {
        if(isActivate)
        {
            Move();
        }
    }
    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        Destroy(gameObject);
    }
    void Move()
    {
        Transform target = Player.instance.transform;
        float direction = (transform.position - target.position).magnitude;

        if(direction > 0)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x, -180, transform.rotation.z);
        }
        else
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x, 0, transform.rotation.z);
        }

        float step =  Speed.CurrentStat * Time.deltaTime; // calculate distance to move
        transform.position = Vector3.MoveTowards(transform.position, target.position, step);
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.TryGetComponent<Player>(out Player player))
        {
            player.TakeDamage(Attack.CurrentStat, transform);
            StartCoroutine(Wait(2f));
        }
    }
    private IEnumerator Wait(float waitTime)
    {
        isActivate = false;
        yield return new WaitForSeconds(waitTime);
        isActivate = true;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Activate")
        {
            isActivate = true;
        }
    }
}