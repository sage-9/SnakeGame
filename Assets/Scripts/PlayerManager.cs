using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private Transform[] SpawnPoints;
    private int playerCount;
    private void Start()
    {
        // Subscribe to player join and leave events
        PlayerInputManager.instance.onPlayerJoined += HandlePlayerJoined;
        PlayerInputManager.instance.onPlayerLeft += HandlePlayerLeft;
    }

    private void HandlePlayerJoined(PlayerInput playerInput)
    {
        Debug.Log($"Player {playerInput.playerIndex} joined the game!");
        playerInput.transform.position = SpawnPoints[playerCount].transform.position;
        playerCount++;
    }

    private void HandlePlayerLeft(PlayerInput playerInput)
    {
        Debug.Log($"Player {playerInput.playerIndex} left the game.");
    }

    private void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        if (PlayerInputManager.instance != null)
        {
            PlayerInputManager.instance.onPlayerJoined -= HandlePlayerJoined;
            PlayerInputManager.instance.onPlayerLeft -= HandlePlayerLeft;
        }
    }
}
