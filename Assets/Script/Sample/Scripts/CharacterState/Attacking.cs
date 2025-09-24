using UnityEngine;
using Hdjsnsi.StateMachine;
using System.Collections.Generic;
using Hdjsnsi.StateMachine.Sample;
using UnityEngine.InputSystem;
using Hdjsnsi.StateMachine.Sample.Enemy;
namespace Hdjsnsi.StateMachine.Sample.Character
{
    public class Attacking : State<Character> 
    {
        private HashSet<GameObject> damageEnemy = new HashSet<GameObject>();
        public override Character Instance { get; set; }
        
        
        // Called when this state is first activated
        public override void Enter()
        {
            damageEnemy.Clear();
            //
            Instance.weaponSlot[Instance.currentWeapon].Hit += HitDamage;
            Instance.animator.SetTrigger("Attack");
            Instance.animator.SetFloat("Speed", 0);
            

        }

        public override void HandleInput(Dictionary<string, InputAction> inputDatas)
        {
            base.HandleInput(inputDatas);
            if (inputDatas["Attack"].triggered && Instance.endAttack)
            {
                damageEnemy.Clear();
                Instance.animator.SetTrigger("Attack");
                Instance.endAttack = false;
            }
            if (inputDatas["Move"].ReadValue<Vector2>() != Vector2.zero && Instance.endAttack)
            {
                Instance.StateMachine.ChangeState<CombatStanding>();
            }
        }

        // Called every frame while this state is active 
        public override void Update()
        {
            Instance.Rotation();
            
            
        }

        // Last called of this state when object change state
        public override void Exit()
        {
            Instance.weaponSlot[Instance.currentWeapon].Hit -= HitDamage;
        }
        //
        void HitDamage(GameObject enemy)
        {
            if (!Instance.canHit) return;
            //
            Skeleton skeleton = enemy.GetComponent<Skeleton>();
            if (skeleton != null)
            {
                if (damageEnemy.Contains(enemy)) return;
                damageEnemy.Add(enemy);
                skeleton.TakeDamage();
            }
                
        }

        
    }
}