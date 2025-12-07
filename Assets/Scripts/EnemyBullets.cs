using UnityEngine;

public class EnemyBullet : Bullet
{
    private void Awake()
    {
        speed = 10f; // Enemy speed
    }

    public override void Fire(Vector3 dir)
    {
        base.Fire(dir);
    }
}
