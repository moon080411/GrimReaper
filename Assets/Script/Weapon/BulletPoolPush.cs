using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPoolPush : MonoBehaviour
{
    private int bulletCount = 4;
    public Stack<GameObject> bulletPool = new Stack<GameObject>();
    [SerializeField] GameObject bulletPrefab;

    private void Awake()
    {
        CreateBulletPool();
    }

    public void PushCheck()
    {
        GameObject bullet = GetBulletInPool();
        bullet.SetActive(true);
        bullet.transform.SetLocalPositionAndRotation(transform.position, transform.rotation);
    }

    private GameObject GetBulletInPool()
    {
        return bulletPool.Count > 0 ? bulletPool.Pop() : Instantiate(bulletPrefab);
    }

    private void CreateBulletPool()
    {
        for (int i = 0; i < bulletCount; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.SetActive(false);
            bulletPool.Push(bullet);
        }
    }
}
