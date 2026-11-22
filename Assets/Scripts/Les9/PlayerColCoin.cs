using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerColCoin : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Coin>()) ManagerCoin.Instance.Coin = 1;
    }
}
