using UnityEngine;
public class BulletType : MonoBehaviour
{
    public DirectionType direction;
    public ColorType color;
}
public enum DirectionType
{
    Left,
    Right
}

public enum ColorType
{
    red,
    blue,
}
