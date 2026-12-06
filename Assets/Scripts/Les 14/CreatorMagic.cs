using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatorMagic : CreatorCharacter
{
    ICharacterBuilder character = new BuilderCharacter();
    public override void CreateCharacter(CharacterSetting prefab, RuntimeAnimatorController controller)
    {
        CharacterSetting idle = character
                            .Reset()
                            .SetPrefabs(prefab)
                            .SetName("Mikita")
                            .SetStats(new CharacterStats(98, 100, 99))
                            .SetAvatar(null)
                            .SetController(controller)
                            .Build();
    }
}
