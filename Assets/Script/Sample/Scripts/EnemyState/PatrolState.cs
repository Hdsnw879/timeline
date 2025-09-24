using UnityEngine;
using Hdjsnsi.StateMachine;
using System.Collections.Generic;
using UnityEngine.AI;
namespace Hdjsnsi.StateMachine.Sample.Enemy
{
    // TODO: Replace 'EntityType' with the actual class this state targets (e.g., Character, Monster, Player, etc.)
    public class PatrolState : State<Skeleton>
    {
        public override Skeleton Instance { get; set; }
        NavMeshAgent agent;

        public override void Enter()
        {
            agent = Instance.GetComponent<NavMeshAgent>();
        }

        // Called every frame while this state is active 
        public override void Update()
        {

        }

        // Last called of this state when object change state
        public override void Exit()
        {

        }

        void Patrol()
        {
            
        }
        
    }
}