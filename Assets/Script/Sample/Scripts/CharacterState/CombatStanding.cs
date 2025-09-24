using UnityEngine;
using Hdjsnsi.StateMachine;
using System.Collections.Generic;
using Hdjsnsi.StateMachine.Sample;
using UnityEngine.InputSystem;
namespace Hdjsnsi.StateMachine.Sample.Character
{
    // TODO: Replace 'EntityType' with the actual class this state targets (e.g., Character, Monster, Player, etc.)
    public class CombatStanding : State<Character>
    {
        public override Character Instance { get; set; }
        bool IsDrawWeapon;
        // Called when this state is first activated
        public override void Enter()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Instance.animator.SetBool("CombatMode", true);
            IsDrawWeapon = false;
        }
        public override void HandleInput(Dictionary<string, InputAction> inputDatas)
        {
            Instance.moveValue = inputDatas["Move"].ReadValue<Vector2>();
            if (inputDatas["Attack"].triggered)
            {
                Instance.StateMachine.ChangeState<Attacking>();
            }

            if (inputDatas["Tab"].triggered)
            {
                Instance.StateMachine.ChangeState<ChangClothState>();
            }
        }
        // Called every frame while this state is active 
        public override void Update()
        {
            Instance.Move(2);
            Instance.Rotation();

            if (Input.GetKeyDown(KeyCode.R))
            {
                // Switch to combat state
                Instance.animator.SetTrigger("DrawWeapon");
                Instance.IsWeaponActive = false;
                IsDrawWeapon = true;
            }
            AnimatorStateInfo info = Instance.animator.GetCurrentAnimatorStateInfo(1);
            if (IsDrawWeapon && info.IsName("Arm.DrawWeapon"))
            {
                if (info.normalizedTime >= .8f)
                {
                    Instance.StateMachine.ChangeState<Standing>();
                }
                return;
            }


            // Blend combat layers down while standing
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                Instance.StateMachine.ChangeState<CombatSprint>();
            }


        }

        // Last called of this state when object change state
        public override void Exit()
        {

        }
    }
}