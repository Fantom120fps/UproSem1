using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Les10EntryPoint : MonoBehaviour
{
    [SerializeField]
    private EnemyLes10 enemy;
    [SerializeField]
    private BulletLes10 bullet;
    private void Start()
    {
        ObjectsPool.Instance.AddObjects(enemy, 10);
        ObjectsPool.Instance.AddObjects(bullet, 10);

        for (int i=0; i < 10; i++)
        {
            GameObject obj = ObjectsPool.Instance.GetObject<EnemyLes10>(enemy);
            obj.transform.position = new Vector3(Random.Range(-20f, 20f), 0, Random.Range(-20f, 20f));
        }
    }
}
