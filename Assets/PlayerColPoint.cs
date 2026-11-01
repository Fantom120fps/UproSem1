using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerColPoint : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Coin>()) ManeegerCoin.Instance.Coin = 1;
    }
}
