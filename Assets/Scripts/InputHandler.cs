using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputActionMap uiActionMap;
    private InputActionMap playerActionMap;
    public static event Action OnConfirmInput;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        playerInput.SwitchCurrentActionMap("UI");

    }

    void Start()
    {
        GameManager.OnGameStateChanged += EnableUIControls;
        GameManager.OnGameStateChanged += EnablePlayerControls;

    }

    void EnableUIControls(GameState newState)
    {
        if (newState != GameState.Play)
        {
            // Enable UI controls for the player
            if (playerInput != null)
            {
                playerInput.SwitchCurrentActionMap("UI");
            }
        }
    }

    void EnablePlayerControls(GameState newState)
    {
        if (newState == GameState.Play)
        {
            // Enable player controls for the player
            if (playerInput != null)
            {
                playerInput.SwitchCurrentActionMap("Player");
            }
        }
    }

    

    public void GetConfirmInput(InputAction.CallbackContext context)
    {
        OnConfirmInput?.Invoke();       
    }

    void OnDisable()
    {
        GameManager.OnGameStateChanged -= EnableUIControls;
        GameManager.OnGameStateChanged -= EnablePlayerControls;
    }
}
