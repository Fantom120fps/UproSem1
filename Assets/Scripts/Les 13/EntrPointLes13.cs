using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntrPointLes13 : MonoBehaviour
{
    [SerializeField]
    CharacterSetting ordinary;
    [SerializeField]
    CharacterSetting magic;
    [SerializeField]
    CharacterSetting cowboy;

    [SerializeField] RuntimeAnimatorController controller;

    private void Start()
    {
        ICharacterBuilder character = new BuilderCharacter();

        CharacterSetting idle = character
            .Reset()
            .SetPrefabs(ordinary)
            .SetName("Nikita")
            .SetStats(new CharacterStats(1000, 1000, 1000))
            .SetAvatar(null)
            .SetController(controller)
            .Build();
        CharacterSetting idle1 = character
           .Reset()
           .SetPrefabs(ordinary)
           .SetName("Viktor")
           .SetStats(new CharacterStats(999, 1012, 1000))
           .SetAvatar(null)
           .SetController(controller)
           .Build();

    }
}
