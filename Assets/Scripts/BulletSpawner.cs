using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private int poolSize = 10;
    [SerializeField] private Transform firePoint;
    [SerializeField] private KeyCode shootKey = KeyCode.Space;

    private ObjectPool<Bullet> bulletPool;

    private void Start()
    {
        bulletPool = new ObjectPool<Bullet>(bulletPrefab, poolSize, transform);
    }

    private void Update()
    {
        if (Input.GetKeyDown(shootKey))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        Bullet bullet = bulletPool.Get();
        bullet.transform.position = firePoint.position;
        bullet.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        bullet.Fire(firePoint.forward);

        StartCoroutine(ReturnAfterDelay(bullet, 2f));
    }

    private System.Collections.IEnumerator ReturnAfterDelay(Bullet bullet, float delay)
    {
        yield return new WaitForSeconds(delay);
        bulletPool.ReturnToPool(bullet);
    }
}
