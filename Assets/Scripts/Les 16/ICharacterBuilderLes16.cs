using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ICharacterBuilderLes16 : MonoBehaviour
{
    ICharacterBuilderLes16 SetPrefabs(GameObject prefabs);
    ICharacterBuilderLes16 SetHat(GameObject hat);
    ICharacterBuilderLes16 SetBag(GameObject bag);
    ICharacterBuilderLes16 SetColor(Color hat);
    GameObject Build();
    ICharacterBuilderLes16 Reset();
}
