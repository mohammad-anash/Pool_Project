using UnityEngine;

public class BossBullet : Bullet
{
    private void Awake()
    {
        speed = 10f;
    }

    public override void Fire(Vector3 dir)
    {
        base.Fire(dir);
    }
}
