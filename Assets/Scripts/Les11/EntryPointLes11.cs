using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntryPointLes11 : MonoBehaviour
{
    private void Awake()
    {
        FindObjectOfType<FSMController>()?.Init();
        FindObjectOfType<FSMControllerLes12>()?.Init();
    }
}
