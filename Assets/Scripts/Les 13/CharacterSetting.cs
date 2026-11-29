using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSetting : MonoBehaviour
{
    private string _nameCharacter;
    private CharacterStats _characterStats;

    public void SetName(string name)
    {
        _nameCharacter = name;
        gameObject.name = $"{_nameCharacter}_character";
    }

    public void SetStats(CharacterStats characterStats)
    {
        this._characterStats = characterStats;
    }
    public override string ToString()
    {
        return $"{_nameCharacter}, stats: {_characterStats.HP};" + $"{_characterStats.damage}; {_characterStats.level}";
    }
}
