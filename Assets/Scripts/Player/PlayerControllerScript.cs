using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerShoot shoot;

    public CheckLineScript Leftcheck;
    public CheckLineScript RightCheck;

    float leftEnterTime;
    float rightEnterTime;

    void Update()
    {
        //--------------------------------
        // 入場時間記録
        //--------------------------------
        if (Leftcheck.currentEnemy != null && leftEnterTime == 0)
            leftEnterTime = Time.time;

        if (Leftcheck.currentEnemy == null)
            leftEnterTime = 0;

        if (RightCheck.currentEnemy != null && rightEnterTime == 0)
            rightEnterTime = Time.time;

        if (RightCheck.currentEnemy == null)
            rightEnterTime = 0;

        //--------------------------------
        // 入力
        //--------------------------------
        bool dPress = Keyboard.current.dKey.wasPressedThisFrame;
        bool fPress = Keyboard.current.fKey.wasPressedThisFrame;

        bool jPress = Keyboard.current.jKey.wasPressedThisFrame;
        bool kPress = Keyboard.current.kKey.wasPressedThisFrame;

        //--------------------------------
        // 左
        //--------------------------------
        if ((dPress || fPress) &&
            Leftcheck.currentEnemy != null)
        {
            float timing = Time.time - leftEnterTime;
            float speed = GetSpeed(timing);

            ColorType color = ColorType.red;

            shoot.Shoot(
                DirectionType.Left,
                color,
                speed,
                Leftcheck.enterPosition
            );
        }

        //--------------------------------
        // 右
        //--------------------------------
        if ((jPress || kPress) &&
            RightCheck.currentEnemy != null)
        {
            float timing = Time.time - rightEnterTime;
            float speed = GetSpeed(timing);

            ColorType color = ColorType.blue;

            shoot.Shoot(
                DirectionType.Right,
                color,
                speed,
                RightCheck.enterPosition
            );
        }
    }

    float GetSpeed(float timing)
    {
        if (timing < 0.3f) return 1.5f;
        if (timing < 0.6f) return 1f;

        return 3f;
    }
}