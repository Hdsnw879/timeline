using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Hdjsnsi.StateMachine
{
    [Serializable]
    public class StateMachine<T>
    {
        protected static List<Type> cacheTypes;
        protected static Dictionary<Type, Func<State<T>>> factoryCache = new();
        protected readonly Dictionary<Type, State<T>> AllStates = new Dictionary<Type, State<T>>();
        protected T Instance;
        protected State<T> previousState;
        protected State<T> currentState;
        public State<T> CurrentState
        {
            get
            {
                return currentState;
            }
        }
        #region Base StateMachine
        //
        public StateMachine(T Instance)
        {
            this.Instance = Instance;
        }
        //
        public void Initialize<TState>() where TState : State<T>
        {
            if (cacheTypes == null)
            {
                Type baseType = typeof(State<T>);
                cacheTypes = AppDomain.CurrentDomain.GetAssemblies()
                    .SelectMany(a => a.GetTypes())
                    .Where(t => !t.IsAbstract && !t.IsInterface && baseType.IsAssignableFrom(t))
                    .ToList();

                // 
                foreach (var type in cacheTypes)
                {
                    if (!factoryCache.ContainsKey(type))
                    {
                        var ctor = type.GetConstructor(Type.EmptyTypes);
                        if (ctor == null) continue;

                        var newExpr = Expression.New(ctor);
                        var lambda = Expression.Lambda<Func<State<T>>>(newExpr).Compile();

                        factoryCache[type] = lambda;
                    }
                }
            }

            foreach (var type in cacheTypes)
            {
                var state = factoryCache[type]();
                state.Instance = this.Instance;
                AddState(state);
            }
            ChangeState<TState>();
        }
        //
        void AddState(State<T> state)
        {
            Type type = state.GetType();
            if (AllStates.ContainsKey(type))
            {
                Debug.LogError($"State {type.Name} already exists");
                return;
            }
            AllStates.Add(type, state);
        }
        //
        public void ChangeState<TState>() where TState : State<T>
        {
            Type type = typeof(TState);
            if (!AllStates.TryGetValue(type, out State<T> state))
            {
                Debug.LogError($"State {type.Name} not found");
                return;
            }
            if (currentState != null)
            {
                previousState = currentState;
            }
            OnExit();
            currentState = state;
            currentState.Instance = Instance;
            OnEnter();
        }
        public void GoBackState()
        {
            OnExit();
            currentState = previousState;
            currentState.Instance = Instance;
            OnEnter();
        }
        public string GetStateName<TState>() where TState : State<T>
        {
            Type type = typeof(TState);
            if (!AllStates.TryGetValue(type, out State<T> state))
            {
                Debug.LogError($"State not found");
                return null;
            }
            return type.Name;
        }
        //
        public bool IsInThisState<TState>() where TState : State<T>
        {
            Type type = typeof(TState);
            if (!AllStates.TryGetValue(type, out State<T> state))
            {
                Debug.LogError($"State not found");
                return false;
            }
            if (currentState == state)
                return true;
            else
                return false;
        }
        //
        public void OnEnter()
        {
            currentState?.Enter();
        }
        //
        public void OnUpdate()
        {
            currentState?.Update();
        }
        //
        public void OnFixedUpdate()
        {
            currentState?.FixedUpdate();
        }
        //
        public void OnLateUpdate()
        {
            currentState?.LateUpdate();
        }
        //
        public void OnExit()
        {
            currentState?.Exit();
        }
        //
        public void CollisionEnter()
        {
            currentState?.OnCollisionEnter();
        }
        //
        public void TriggerEnter()
        {
            currentState?.OnTriggerEnter();
        }
        #endregion
        //
        //
        //
        #region Extentsion Input System Handle
#if ENABLE_INPUT_SYSTEM
        protected PlayerInput playerInput;
        protected readonly Dictionary<string, InputAction> inputDatas = new Dictionary<string, InputAction>();
        public void InitializeInput<TState>(PlayerInput _playerInput) where TState : State<T>
        {
            if (_playerInput == null)
                Debug.LogError("PlayerInput in State Machine is null");
            playerInput = _playerInput;
            Initialize<TState>();
            EnableInputActions();
        }
        void EnableInputActions()
        {
            if (playerInput == null) return;

            foreach (InputActionMap actionMap in playerInput.actions.actionMaps)
            {
                foreach (InputAction action in actionMap)
                {
                    inputDatas[action.name] = action;
                    action.started += OnInputStarted;
                    action.performed += OnInputPerformed;
                    action.canceled += OnInputCanceled;
                }
            }
        }
        void DisableInputActions()
        {
            if (playerInput == null) return;
            foreach (InputActionMap actionMap in playerInput.actions.actionMaps)
            {
                foreach (InputAction action in actionMap)
                {
                    action.started -= OnInputStarted;
                    action.performed -= OnInputPerformed;
                    action.canceled -= OnInputCanceled;
                }
            }
        }
        //
        void OnInputStarted(InputAction.CallbackContext context)
        {
            currentState.HandleInput(inputDatas);
        }

        void OnInputPerformed(InputAction.CallbackContext context)
        {
            currentState.HandleInput(inputDatas);
        }
        void OnInputCanceled(InputAction.CallbackContext context)
        {
            currentState.HandleInput(inputDatas);
        }
        //API
        public void EnableInput()
        {
            DisableInputActions();
            EnableInputActions();
        }
        public void DisableInputs()
        {
            DisableInputActions();
        }


#endif
        #endregion

    }
}