using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatorFireCharacter : AbstractFactoryCharacter
{
    ICharacterBuilder character = new BuilderCharacter();
    public override void CreateCowboy(CharacterSetting prefab, RuntimeAnimatorController controller)
    {
        CharacterSetting idle = character
                                .Reset()
                                .SetPrefabs(prefab)
                                .SetName("CowboyArseniy")
                                .SetStats(new CharacterStats(98, 100, 99))
                                .SetAvatar(null)
                                .SetController(controller)
                                .Build();
                               
        foreach (var mat in idle.GetComponentsInChildren<Renderer>())
        {
            Material material = mat.material;
            material.color = Color.red;
            mat.material = material;
        }
    }

    public override void CreateMagic(CharacterSetting prefab, RuntimeAnimatorController controller)
    {
        CharacterSetting idle = character
                              .Reset()
                              .SetPrefabs(prefab)
                              .SetName("Mikita")
                              .SetStats(new CharacterStats(98, 100, 99))
                              .SetAvatar(null)
                              .SetController(controller)
                              .Build();

        foreach(var mat in idle.GetComponentsInChildren<Renderer>())
        {
            Material material = mat.material;
            material.color = Color.red;
            mat.material = material;
        }
    }

    public override void CreateOrdinary(CharacterSetting prefab, RuntimeAnimatorController controller)
    {
        CharacterSetting idle = character
                          .Reset()
                          .SetPrefabs(prefab)
                          .SetName("Vector3_and_Static")
                          .SetStats(new CharacterStats(98, 100, 99))
                          .SetAvatar(null)
                          .SetController(controller)
                          .Build();
                               
        foreach (var mat in idle.GetComponentsInChildren<Renderer>())
        {
            Material material = mat.material;
            material.color = Color.red;
            mat.material = material;
        }
    }
}
