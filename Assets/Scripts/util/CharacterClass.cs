using System;
using UnityEngine;

public class CharacterClass : MonoBehaviour
{
    public Stat Health;
    public Stat Speed;
    public Stat Attack;
    [SerializeField] float health = 100;
    [SerializeField] float moveSpeed = 5;
    [SerializeField] float attack = 2;

    protected virtual void Awake()
    {
        Health = new Stat(health);
        Speed = new Stat(moveSpeed);
        Attack = new Stat(attack);
    }
    public virtual void TakeDamage(float damage)
    {
        Debug.Log($"{name} : take damage");
        Health.UpdateStat(-1 * damage);
    }
}

