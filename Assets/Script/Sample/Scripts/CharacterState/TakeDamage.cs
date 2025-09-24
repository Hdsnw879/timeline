using UnityEngine;
using Hdjsnsi.StateMachine;
using System.Collections.Generic;
namespace Hdjsnsi.StateMachine.Sample.Character
{
    // TODO: Replace 'EntityType' with the actual class this state targets (e.g., Character, Monster, Player, etc.)
    public class TakeDamage : State<Character>
    {
        public override Character Instance { get; set; }

        // Called when this state is first activated
        public override void Enter()
        {

        }

        // Called every frame while this state is active 
        public override void Update()
        {
            var info = Instance.animator.GetCurrentAnimatorStateInfo(0);
            if (info.IsName("TakeDamage") && info.normalizedTime >= 0.8f)
            {
                if (Instance.animator.GetBool("CombatMode"))
                {
                    Instance.StateMachine.ChangeState<CombatStanding>();
                }
                else
                {
                    Instance.StateMachine.ChangeState<CombatStanding>();
                }
            }
        }

        // Last called of this state when object change state
        public override void Exit()
        {

        }
        // Even have FixedUpdate and LateUpdate
    }
}