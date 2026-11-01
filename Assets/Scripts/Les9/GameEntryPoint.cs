using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEntryPoint : MonoBehaviour
{
    [SerializeField] private CreatePlayer _createPlayer;
    [SerializeField] private FindCharacter[] _findCharacters;

    private void Awake()
    {
        _createPlayer.Init();
        foreach (var enemy in _findCharacters)
            enemy.Init();
    }
}
