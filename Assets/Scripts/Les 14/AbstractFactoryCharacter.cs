using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractFactoryCharacter 
{
    public abstract void CreateOrdinary(CharacterSetting prefab, RuntimeAnimatorController controller);
    public abstract void CreateMagic(CharacterSetting prefab, RuntimeAnimatorController controller);
    public abstract void CreateCowboy(CharacterSetting prefab, RuntimeAnimatorController controller);
}
