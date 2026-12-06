using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntryPointLes14F2 : MonoBehaviour
{
    [SerializeField]
    CharacterSetting ordinary;
    [SerializeField]
    CharacterSetting magic;
    [SerializeField]
    CharacterSetting cowboy;

    [SerializeField] RuntimeAnimatorController controller;

    AbstractFactoryCharacter creator = new CreatorFireCharacter();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            creator = new CreatorWaterCharacter();
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            creator = new CreatorFireCharacter();
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            
            creator.CreateOrdinary(ordinary, controller);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
           
            creator.CreateMagic(magic, controller);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            
            creator.CreateCowboy(cowboy, controller);
        }
    }
}
