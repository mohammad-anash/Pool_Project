using UnityEngine;

public class PlayerBullet : Bullet
{
    private void Awake()
    {
        speed = 20f; // Player faster bullet
    }

    public override void Fire(Vector3 dir)
    {
        base.Fire(dir);
    }
}
