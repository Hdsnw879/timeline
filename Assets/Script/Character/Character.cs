// using Hdjsnsi.InputStateMachine;
// using UnityEngine;
// using UnityEngine.InputSystem;

// public class Character : MonoBehaviour
// {
//     private InputStateMachine<Character> charaterStateMachine;
//     void Awake()
//     {
//         CharacterIdleState characterIdleState = new CharacterIdleState();
//         PlayerInput input = FindAnyObjectByType<PlayerInput>();
//         charaterStateMachine = new InputStateMachine<Character>(characterIdleState, input);
//     }
//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {

//     }

//     // Update is called once per frame
//     void Update()
//     {
//         charaterStateMachine.OnHandleInput();
//         charaterStateMachine.OnUpdate();
//     }
// }
