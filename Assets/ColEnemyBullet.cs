using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColEnemyBullet : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<BulletLes10>())
            ObjectsPool.Instance.ReturnObject(this);
    }
}
