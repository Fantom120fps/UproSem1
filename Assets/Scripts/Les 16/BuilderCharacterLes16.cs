using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuilderCharacterLes16 : ICharacterBuilderLes16
{

    GameObject prefabCharacter;
    GameObject prefabHat;
    GameObject prefabBag;
    Color colorHatAndBag;

    public GameObject Build()
    {
        GameObject character = GameObject.Instantiate(prefabCharacter);

        Transform pointHat = character.GetComponentInChildren<PointHat>().transform;
        GameObject hat = GameObject.Instantiate(prefabHat, pointHat.position, Quaternion.identity, pointHat);

        Transform pointBag = character.GetComponentInChildren<PointBag>().transform;
        GameObject bag = GameObject.Instantiate(prefabBag, pointBag.position, prefabBag.transform.rotation,
            pointBag);

        ChangeColor(hat);
        ChangeColor(bag);

        return character;
    }

    private void ChangeColor(GameObject obj)
    {
        Material mat = obj.GetComponent<Renderer>().material;
        mat.color = colorHatAndBag;
        obj.GetComponent<Renderer>().material = mat;
    }

    public ICharacterBuilderLes16 Reset()
    {
        prefabBag = null;
        prefabCharacter = null;
        prefabHat = null;
        colorHatAndBag = Color.white;
        return this;
    }

    public ICharacterBuilderLes16 SetBag(GameObject bag)
    {
        prefabBag = bag;
        return this;
    }

    public ICharacterBuilderLes16 SetColor(Color hat)
    {
        colorHatAndBag = hat;
        return this;
    }

    public ICharacterBuilderLes16 SetHat(GameObject hat)
    {
        prefabHat = hat;
        return this;
    }

    public ICharacterBuilderLes16 SetPrefabs(GameObject prefabs)
    {
        prefabCharacter = prefabs;
        return this;
    }
}



