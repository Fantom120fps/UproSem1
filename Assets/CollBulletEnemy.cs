using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollBulletEnemy : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<EnemyLes10>())
            ObjectsPool.Instance.ReturnObject(this);
    }
}
