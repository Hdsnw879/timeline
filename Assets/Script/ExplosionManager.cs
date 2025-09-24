using UnityEngine;

public class ExplosionManager : MonoBehaviour
{
    public Transform Center;
    public float explosionPower = 10;
    public float range = 100;
    private Rigidbody[] rbs;
    void Awake()
    {
        rbs = FindObjectsByType<Rigidbody>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Explosion();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void Explosion()
    {
        foreach (var rb in rbs)
        {
            rb.isKinematic = false;
            Animator animator = rb.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                animator.gameObject.SetActive(false);
            }
            rb.AddExplosionForce(explosionPower, Center.position, range);
        }
    }
}
