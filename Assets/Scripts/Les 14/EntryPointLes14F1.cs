using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntryPointLes14F1 : MonoBehaviour
{
    [SerializeField]
    CharacterSetting ordinary;
    [SerializeField]
    CharacterSetting magic;
    [SerializeField]
    CharacterSetting cowboy;

    [SerializeField] RuntimeAnimatorController controller;

    CreatorCharacter creator;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            creator = new CreatorOrdinary();
            creator.CreateCharacter(ordinary, controller);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            creator = new CreatorMagic();
            creator.CreateCharacter(magic, controller);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            creator = new CreatorCowboy();
            creator.CreateCharacter(cowboy, controller);
        }
    }
}
