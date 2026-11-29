using UnityEngine;

public interface ICharacterBuilder
{
    ICharacterBuilder SetPrefabs(CharacterSetting prefabs);
    ICharacterBuilder SetName(string name);
    ICharacterBuilder SetStats(CharacterStats stats);
    ICharacterBuilder SetAvatar(Avatar avatar);
    ICharacterBuilder SetController(RuntimeAnimatorController controller);
    CharacterSetting Build();
    ICharacterBuilder Reset();
}
