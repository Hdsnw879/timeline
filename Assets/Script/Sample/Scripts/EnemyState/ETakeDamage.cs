using UnityEngine;
using Hdjsnsi.StateMachine;
using System.Collections.Generic;

namespace Hdjsnsi.StateMachine.Sample.Enemy
{
    // TODO: Replace 'EntityType' with the actual class this state targets (e.g., Character, Monster, Player, etc.)
    public class ETakeDamage : State<Skeleton>
    {
        public override Skeleton Instance { get; set; }

        // Called when this state is first activated
        public override void Enter()
        {
            Instance.animator.SetTrigger("TakeDamage");
        }

        // Called every frame while this state is active 
        public override void Update()
        {
            var info = Instance.animator.GetCurrentAnimatorStateInfo(0);
            if (info.IsName("TakeDamage"))
            {
                if(info.normalizedTime >= .95f)
                    Instance.StateMachine.ChangeState<PatrolState>();
            }
        }

        // Last called of this state when object change state
        public override void Exit()
        {

        }
        // Even have FixedUpdate and LateUpdate
    }
}