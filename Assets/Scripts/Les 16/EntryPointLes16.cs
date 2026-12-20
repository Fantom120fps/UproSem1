using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntryPointLes16 : MonoBehaviour
{
    [SerializeField]
    private GameObject character;
    [SerializeField]
    private GameObject bag;
    [SerializeField]
    private GameObject hat;

    private void Start()
    {
        ICharacterBuilderLes16 character = new BuilderCharacterLes16();

        GameObject idle1 = character
                            .Reset()
                            .SetPrefabs(this.character)
                            .SetHat(hat)
                            .SetBag(bag)
                            .SetColor(Color.red)
                            .Build();

        GameObject idle2 = character
                         .Reset()
                         .SetPrefabs(this.character)
                         .SetHat(hat)
                         .SetBag(bag)
                         .SetColor(Color.green)
                         .Build();

        GameObject idle3 = character
                         .Reset()
                         .SetPrefabs(this.character)
                         .SetHat(hat)
                         .SetBag(bag)
                         .SetColor(Color.blue)
                         .Build();

    }
}
