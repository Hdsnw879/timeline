using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterInput : MonoBehaviour
{
    private PlayerInput playerInput;
    // InputAction
    private InputAction m_MoveAction;
    private InputAction m_JumpAction;
    private InputAction m_SprintAction;
    // Value Action
    private Vector2 m_MoveValue;
    void Awake()
    {
        playerInput = FindAnyObjectByType<PlayerInput>();
        InitilizeAction();
    }
    //
    void InitilizeAction()
    {
        m_MoveAction = playerInput.actions["Move"];
        m_JumpAction = playerInput.actions["Jump"];
        m_SprintAction = playerInput.actions["Sprint"];
    }
    //
    void OnEnable()
    {
        m_MoveAction.performed += x => m_MoveValue = x.ReadValue<Vector2>();
        m_MoveAction.canceled += x => m_MoveValue = Vector2.zero;
    }
    //
    void OnDisable()
    {
        m_MoveAction.Disable();
        m_JumpAction.Disable();
        m_SprintAction.Disable();
    }

    #region Input API
    public float Horizontal() => m_MoveValue.x;
    public float Vertical() => m_MoveValue.y;
    public bool JumpPress() => m_JumpAction.triggered;
    public bool SprintPress() => m_SprintAction.IsPressed();

    #endregion
}
