using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private Transform[] SpawnPoints;
    [SerializeField] private Color[] playerColors;
    private int playerCount;
    private void Start()
    {
        // Subscribe to player join and leave events
        PlayerInputManager.instance.onPlayerJoined += HandlePlayerJoined;
        PlayerInputManager.instance.onPlayerLeft += HandlePlayerLeft;
        GameManager.OnGameStateChanged += CloseLobby;
    }

    private void HandlePlayerJoined(PlayerInput playerInput)
    {
        Debug.Log($"Player {playerInput.playerIndex} joined the game!");
        playerInput.transform.position = SpawnPoints[playerCount].transform.position;
        SpriteRenderer[] playerSprite = playerInput.gameObject.GetComponentsInChildren<SpriteRenderer>();
        if (playerSprite != null && playerCount < playerColors.Length)
        {
            foreach (SpriteRenderer sprite in playerSprite)
            {
                sprite.color = playerColors[playerCount];
            }
        }
        playerCount++;
    }

    private void HandlePlayerLeft(PlayerInput playerInput)
    {
        Debug.Log($"Player {playerInput.playerIndex} left the game.");
    }
    private void CloseLobby(GameState newState)
    {
        if (newState == GameState.Initialise)
        {
            // Close the lobby and start the game
            PlayerInputManager.instance.DisableJoining();
            Debug.Log("Lobby closed. Starting the game...");
            // You can add additional logic here to transition to the game scene or start the game logic.
        }
    }
    private void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        if (PlayerInputManager.instance != null)
        {
            PlayerInputManager.instance.onPlayerJoined -= HandlePlayerJoined;
            PlayerInputManager.instance.onPlayerLeft -= HandlePlayerLeft;
            GameManager.OnGameStateChanged -= CloseLobby;
        }
    }
    

}
