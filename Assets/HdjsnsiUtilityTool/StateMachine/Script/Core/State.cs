using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Hdjsnsi.StateMachine
{
    public abstract class State<T>
    {
        //Base State Machine
        public abstract T Instance { get; set; }
        public virtual void Enter() { }
        public virtual void Update() { }
        public virtual void FixedUpdate() { }
        public virtual void LateUpdate() { }
        public virtual void Exit() { }
        public virtual void OnCollisionEnter() { }
        public virtual void OnTriggerEnter() { }
        //Extension Handle Input
#if ENABLE_INPUT_SYSTEM
        public virtual void HandleInput(Dictionary<string, InputAction> inputDatas) { }
#endif

    }
    //
}

