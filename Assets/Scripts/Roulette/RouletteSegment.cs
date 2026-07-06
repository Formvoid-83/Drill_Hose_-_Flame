using UnityEngine;

public enum AttackType { Water, Fire, Drill, Random }

[System.Serializable]
public class RouletteSegment
{
    public AttackType type;
    [Tooltip("Angle (degrees) at which this segment STARTS, measured clockwise from top (0°).")]
    public float startAngle;   // e.g. 0, 90, 180, 270
    public float endAngle;   
}