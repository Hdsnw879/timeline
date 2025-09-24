using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class CharacterMove : MonoBehaviour
{
    public LayerMask GroundLayer;
    public float SpeedValue = 2;
    public float SprintValue = 4;
    public float JumpValue = 2;
    public float LinearDamping = 10;
    private CharacterInput m_Input;
    private Rigidbody m_Rig;
    private CapsuleCollider m_Collider;
    private bool m_IsGrounded;
    private bool m_IsSprint;
    void Awake()
    {
        m_Input = GetComponentInChildren<CharacterInput>();
        m_Rig = GetComponent<Rigidbody>();
        m_Collider = GetComponent<CapsuleCollider>();
        SetupComponent();
    }
    void SetupComponent()
    {
        //Rigidbody
        m_Rig.freezeRotation = true;
        //Collider
        m_Collider.center = new Vector3(0, .95f, 0);
        m_Collider.radius = .2f;
        m_Collider.height = 2;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        m_IsSprint = m_Input.SprintPress();
        Move();
        Jump();
        Grounded();
    }
    void Jump()
    {
        if (m_Input.JumpPress() && m_IsGrounded)
        {
            m_Rig.AddForce(Vector3.up * JumpValue, ForceMode.Impulse);
        }
    }
    void Move()
    {
        float speed = Speed();
        //
        float Vertical = m_Input.Vertical();
        float Horizontal = m_Input.Horizontal();
        //
        Vector3 direction = transform.forward * Vertical + transform.right * Horizontal;
        m_Rig.AddForce(direction * speed * 10, ForceMode.Force);
        LimitVelocity();

    }
    void LimitVelocity()
    {
        Vector3 currentVel = new Vector3(m_Rig.linearVelocity.x, 0, m_Rig.linearVelocity.z);
        //
        float speed = Speed();
        //
        if (currentVel.sqrMagnitude > speed * speed)
        {
            Vector3 limitVel = currentVel.normalized * speed;
            m_Rig.linearVelocity = new Vector3(limitVel.x,m_Rig.linearVelocity.y,limitVel.z);
        }
    }
    float Speed()
    {
        return m_IsSprint ? SprintValue : SpeedValue;
    }
    void Grounded()
    {
        if (Physics.Raycast(transform.position, Vector3.down, 0.2f, GroundLayer.value))
        {
            m_IsGrounded = true;
            m_Rig.linearDamping = LinearDamping;
        }
        else
        {
            m_IsGrounded = false;
            m_Rig.linearDamping = 5;
            m_Rig.AddForce(Vector3.down * SpeedValue, ForceMode.Force);
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.DrawLine(transform.position, -transform.up * SpeedValue);
    }
}
[Serializable]
public enum Viewpoint
{
    FirstPerson,
    ThirdPerson
}
