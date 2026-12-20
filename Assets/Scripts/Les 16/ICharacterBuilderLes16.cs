using UnityEngine;

public interface ICharacterBuilderLes16
{
    ICharacterBuilderLes16 SetPrefabs(GameObject prefabs);
    ICharacterBuilderLes16 SetHat(GameObject hat);
    ICharacterBuilderLes16 SetBag(GameObject bag);
    ICharacterBuilderLes16 SetColor(Color hat);
    GameObject Build();
    ICharacterBuilderLes16 Reset();
}
