using UnityEngine;
using Hdjsnsi.StateMachine;
using System.Collections.Generic;
using Hdjsnsi.StateMachine.Sample.Character;
using UnityEngine.InputSystem;

// TODO: Replace 'EntityType' with the actual class this state targets (e.g., Character, Monster, Player, etc.)
public class ChangClothState : State<Character>
{
    public override Character Instance { get; set; }

    // Called when this state is first activated
    public override void Enter()
    {
        Instance.ChangeClothCharacter.SetActive(true);
        Instance.playerCamera.gameObject.SetActive(false);
        CharacterLoadCloth loadCloth = Instance.GetComponent<CharacterLoadCloth>();
        loadCloth.ChangeClothUI();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public override void HandleInput(Dictionary<string, InputAction> inputDatas)
    {
        base.HandleInput(inputDatas);

        if (inputDatas["Tab"].triggered)
        {
            Instance.StateMachine.ChangeState<CombatStanding>();
        }
    }
    // Called every frame while this state is active 
    public override void Update()
    {

    }

    // Last called of this state when object change state
    public override void Exit()
    {
        Instance.ChangeClothCharacter.SetActive(false);
        Instance.playerCamera.gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    // Even have FixedUpdate and LateUpdate
}