using System.Linq;
using Hdjsnsi.StateMachine;
using Hdjsnsi.StateMachine.Sample.Enemy;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Hdjsnsi.StateMachine.Sample.Character
{
    public class Character : MonoBehaviour, IHitAnimation
    {
        public StateMachine<Character> StateMachine;
        public int Heath = 10;
        public WeaponSlot[] weaponSlot;
        [HideInInspector] public Rigidbody rb;
        [HideInInspector] public Animator animator;
        [HideInInspector] public Camera Ccamera;
        [HideInInspector] public Vector2 moveValue;
        [HideInInspector] public bool IsWeaponActive;
        public int currentWeapon;
        public Camera playerCamera;
        public GameObject ChangeClothCharacter;
        private PlayerInput playerInput;
        public bool endAttack;
        public bool canHit;
        private Vector3 dir;
        void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            rb = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();
            weaponSlot = GetComponentsInChildren<WeaponSlot>(true);
            //
            currentWeapon = weaponSlot.Where    (t => t.gameObject.activeSelf).FirstOrDefault().gameObject.transform.GetSiblingIndex();
            IsWeaponActive = false;
            ActiveWeapon();
            Ccamera = Camera.main;
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            StateMachine = new StateMachine<Character>(this);
            StateMachine.InitializeInput<Standing>(playerInput);
        }

        // Update is called once per frame
        void Update()
        {
            StateMachine.OnUpdate();
        }
        
        void FixedUpdate()
        {
            StateMachine.OnFixedUpdate();
        }

        public void Move(float speed)
        {
            // Smooth animation blending for Speed
            float targetSpeed = (moveValue.x == 0 && moveValue.y == 0) ? 0f : speed;
            float currentSpeed = animator.GetFloat("Speed");
            float smoothSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 5f);
            animator.SetFloat("Speed", smoothSpeed);
            if (moveValue.x == 0 && moveValue.y == 0)
            {
                return;
            }

            dir = (moveValue.x * Ccamera.transform.right + moveValue.y * Ccamera.transform.forward).normalized;
            dir.y = 0;
            LimitVel(speed);
            rb.AddForce(dir * speed * 100, ForceMode.Force);

        }
        public void Rotation()
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 0.1f);
        }
        void LimitVel(float speed)
        {
            Vector3 curVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            if (curVel.sqrMagnitude > speed * speed)
            {
                Vector3 limitVel = curVel * speed;
                rb.linearVelocity = new Vector3(limitVel.x, rb.linearVelocity.y, limitVel.z);
            }
        }

        public void ActiveWeapon()
        {
            weaponSlot[currentWeapon].gameObject.SetActive(IsWeaponActive);
        }


        public void TakeDamage()
        {
            Heath--;
            if (Heath <= 0)
            {
                Debug.Log("Character Death");
            }
        }

        public void CanHit()
        {
            canHit = true;
        }
        public void EndAttack()
        {
            endAttack = true;
            canHit = false;
        }
    }
    
}
