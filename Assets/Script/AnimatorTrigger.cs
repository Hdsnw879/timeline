using UnityEngine;

public class AnimatorTrigger : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject sword;
    [SerializeField] private GameObject swordOnShoulder;
    public bool isEquipping;
    public bool isEquip;
    public bool isAttacking;
    public bool isBlock;
    private float timeSinceAttack;
    public int currentAttack = 0;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        timeSinceAttack += Time.deltaTime;
        Attack();
        Equip();
        Block();
    }
    void Equip()
    {
        if (Input.GetKeyDown(KeyCode.R) && animator.GetBool("Grounded"))
        {
            isEquipping = true;
            animator.SetTrigger("Equip");
        }
    }
    public void ActiveWeapon()
    {
        if (!isEquip)
        {
            sword.SetActive(true);
            swordOnShoulder.SetActive(false);
            isEquip = true;
        }
        else
        {
            sword.SetActive(false);
            swordOnShoulder.SetActive(true);
            isEquip = false;
        }
    }
    public void Equipped()
    {
        isEquipping = false;
    }
    void Attack()
    {
        if (Input.GetMouseButtonDown(0) && animator.GetBool("Grounded"))
        {
            if (!isEquip) return;
            currentAttack++;
            isAttacking = true;
            // if (currentAttack > 3)
            //     currentAttack = 1;
            // if (timeSinceAttack > 1.0f)
            //     currentAttack = 1;
            animator.SetTrigger("Attack");
            timeSinceAttack = 0;
        }
    }
    void Block()
    {
        if (Input.GetKey(KeyCode.Mouse1) && animator.GetBool("Grounded"))
        {
            animator.SetBool("IsBlock", true);
            isBlock = true;
        }
        else
        {
            animator.SetBool("IsBlock", false);
            isBlock = false;
        }
    }
    public void ResetAttack()
    {
        isAttacking = false;
    }
    public void RootMotionOn()
    {
        animator.applyRootMotion = true;
    }
    public void RootMotionOff()
    {
        animator.applyRootMotion = false;
    }
    
}
