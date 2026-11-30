using UnityEngine;
using UnityEngine.InputSystem;

public class TestAnimationKey : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private string Bool_Walk = "IsWalking"; 
    [SerializeField] private string Bool_Attack = "IsAttacking";

    private bool IsWalking = false;
    private bool IsAttacking = false;
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            IsWalking = !IsWalking;
            anim.SetBool(Bool_Walk, IsWalking);
        }

      if (Input.GetKeyDown(KeyCode.J))
      {
            IsAttacking = !IsAttacking;
            anim.SetBool(Bool_Attack, IsAttacking);
      }

    }
}
