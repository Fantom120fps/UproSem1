using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManeegerCoin : Singleton<ManeegerCoin>
{
    [SerializeField]private int coin;

    public int Coin
    {
        get => coin;
        set => coin += value;
    }
}
