using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuilderCharacter : ICharacterBuilder
{
    private CharacterSetting prefabs;
    private string prefabName;
    private CharacterStats prefabCharacterStats;
    private Avatar avatar;
    private RuntimeAnimatorController controller;

    public ICharacterBuilder SetAvatar(Avatar avatar)
    {
        this.avatar = avatar;

        return this;
    }
    public ICharacterBuilder SetController(RuntimeAnimatorController controller)
    {
        this.controller = controller;

        return this;
    }

    public ICharacterBuilder SetStats(CharacterStats prefabCharacterStats)
    {
        this.prefabCharacterStats = prefabCharacterStats;

        return this;
    }

    public ICharacterBuilder SetName(string name)
    {
        this.prefabName = name;

        return this;
    }

    public ICharacterBuilder SetPrefabs(CharacterSetting prefabs)
    {
        this.prefabs = prefabs;
        return this;
    }

    public CharacterSetting Build()
    {
        CharacterSetting characterSettings = Object.Instantiate(prefabs);

        characterSettings.SetName(prefabName);
        characterSettings.SetStats(prefabCharacterStats);

        Debug.Log(characterSettings.ToString());

        CharecterAnim characterAnim = characterSettings.gameObject.AddComponent<CharecterAnim>();

        characterAnim.FindAnimator();
        characterAnim.SetAvatar(avatar);
        characterAnim.SetController(controller);

        return characterSettings;
    }

    public ICharacterBuilder Reset()
    {
        prefabs = null;
        prefabCharacterStats = null;
        prefabName = null;
        avatar = null;
        controller = null;

        return this;
    }
}



