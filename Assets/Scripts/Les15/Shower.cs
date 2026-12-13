using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shower : MonoBehaviour
{
    [SerializeField] private GameObject prefabShower;
    [SerializeField] private Vector3 positionShowerhead;

    public void ClickButton()
    {
        Instantiate(prefabShower, positionShowerhead, Quaternion.identity);
    }
}
