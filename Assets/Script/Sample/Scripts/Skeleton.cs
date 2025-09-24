using Hdjsnsi.StateMachine;
using UnityEngine;
using UnityEngine.AI;
namespace Hdjsnsi.StateMachine.Sample.Enemy
{
    public class Skeleton : MonoBehaviour
    {
        public int Health = 3;
        public bool UseManage;
        public StateMachine<Skeleton> StateMachine;
        [HideInInspector] public Animator animator;
        public string CurrentState; 
        private GameObject player;
        public NavMeshAgent agent;
        bool isDead;
        float timePassed;
        float newDestinationCD = 0.9f;
        private ParticleSystem bloodFX;
        [Header("Combat")]
        [SerializeField] public float attackCD = 3f;
        [SerializeField] public float attackRange = 1f;
        [SerializeField] public float aggroRange = 4f;
        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            bloodFX = GetComponentInChildren<ParticleSystem>();
            animator = GetComponent<Animator>();
            StateMachine = new StateMachine<Skeleton>(this);
            
            player = GameObject.FindGameObjectWithTag("Player");
            isDead = false;
            if(bloodFX != null)
                bloodFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            agent.SetDestination(player.transform.position);

            if (isDead) return;
            animator.SetFloat("Speed", agent.velocity.magnitude / agent.speed);
 
            if (player == null)
            {
                return;
            }
    
            if (timePassed >= attackCD)
            {
                if (Vector3.Distance(player.transform.position, transform.position) <= attackRange)
                {
                    animator.SetTrigger("Attack");
                    timePassed = 0;
                }
            }
            timePassed += Time.deltaTime;
            float distanceToAggro = Vector3.Distance(player.transform.position, transform.position);
            if (newDestinationCD <= 0 && distanceToAggro <= aggroRange)
            {
                newDestinationCD = 1;
                agent.SetDestination(player.transform.position);
            }
            
            newDestinationCD -= Time.deltaTime;
            transform.LookAt(player.transform);
        }

        public void TakeDamage()
        {
            if (isDead) return;
            Health--;
            // CameraShake.Instance.ShakeCamera(2f, 0.2f);
            BloodFX();
            if (Health <= 0)
            {
                Debug.Log("Death");
                animator.enabled = false;
                agent.enabled = false;
                isDead = true;
                KnockBack();
                GetComponent<Collider>().enabled = false;
                return;
            }
            
        }

        void KnockBack()
        {
            var rbs = GetComponentsInChildren<Rigidbody>();
            foreach (Rigidbody rb in rbs)
            {
                rb.AddForce(-transform.forward.normalized * 10,ForceMode.Impulse);
            }
        }

        void BloodFX()
        {
            if (bloodFX == null) return;

            // Reset particle về trạng thái ban đầu
            bloodFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            // Random rotation
            float randomY = Random.Range(0f, 360f);
            float randomX = Random.Range(-30f, 30f); 
            float randomZ = Random.Range(-30f, 30f);

            bloodFX.transform.rotation = Quaternion.Euler(randomX, randomY, randomZ);

            // Chạy lại từ đầu
            bloodFX.Play();
        }


        void OnTriggerEnter(Collider other)
        {
            // if (other.gameObject.layer == LayerMask.NameToLayer("PlayerWeapon"))
            // {
            //     TakeDamage();
            // }
        }

    }
}