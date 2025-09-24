using UnityEngine;
using Hdjsnsi.StateMachine;
using System.Collections.Generic;
using Hdjsnsi.StateMachine.Sample;
using UnityEngine.InputSystem;
namespace Hdjsnsi.StateMachine.Sample.Character
{
    // TODO: Replace 'EntityType' with the actual class this state targets (e.g., Character, Monster, Player, etc.)
    public class CombatSprint : State<Character>
    {
        public override Character Instance { get; set; }

        // Called when this state is first activated
        public override void Enter()
        {

        }
        public override void HandleInput(Dictionary<string, InputAction> inputDatas)
        {
            Instance.moveValue = inputDatas["Move"].ReadValue<Vector2>();
        }
        // Called every frame while this state is active 
        public override void Update()
        {
            Instance.Move(4);
            Instance.Rotation();
            if (Input.GetKeyDown(KeyCode.LeftShift) || Instance.moveValue == Vector2.zero)
            {
                Instance.StateMachine.ChangeState<CombatStanding>();
            }
        }

        

        // Last called of this state when object change state
        public override void Exit()
        {

        }
    }
}