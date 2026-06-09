using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;

    public Transform shotPointLeft;
    public Transform shotPointRight;

    public void Shoot(
        DirectionType direction,
        ColorType color,
        float speedMultiplier,
        Vector2 targetPos)
    {
        //--------------------------------
        // 発射位置
        //--------------------------------
        Transform usePoint =
            (direction == DirectionType.Left)
            ? shotPointLeft
            : shotPointRight;

        //--------------------------------
        // 弾生成
        //--------------------------------
        GameObject bullet = Instantiate(
            bulletPrefab,
            usePoint.position,
            Quaternion.identity
        );

        //--------------------------------
        // BulletType取得
        //--------------------------------
        BulletType bulletType =
            bullet.GetComponent<BulletType>();

        bulletType.direction = direction;
        bulletType.color = color;

        //--------------------------------
        // ShotScript
        //--------------------------------
        ShotScript shot =
            bullet.GetComponent<ShotScript>();

        float baseSpeed = shot.speed;
        shot.speed = baseSpeed * speedMultiplier;

        shot.targetPosition = targetPos;

        //--------------------------------
        // 色変更
        //--------------------------------
        SpriteRenderer sr =
            bullet.GetComponentInChildren<SpriteRenderer>();

        if (sr != null)
        {
            switch (color)
            {
                case ColorType.red:
                    sr.color = Color.red;
                    break;

                case ColorType.blue:
                    sr.color = Color.blue;
                    break;
            }
        }

        shot.Initialize();
    }
}