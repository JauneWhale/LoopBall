using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public struct SpeedPattern
{
    public SpeedPatternMode mode;
    public Vector3 speedDir;
    public float acceleration;
    public Vector3 GetMovementDiff(ref float speed)
    {
        speed += Time.fixedDeltaTime * acceleration;
        return speedDir * speed;
    }
}

public enum SpeedPatternMode
{
    Left = 0,
    Right,
    Up,
    Down,
    Vertical,
}

[CreateAssetMenu(menuName = "Assets/Create SpeedPatternConfig")]
public class SpeedPatternConfig : ScriptableObject
{
    [SerializeField]
    private SpeedPattern[] speedPatterns;

    private Dictionary<SpeedPatternMode, SpeedPattern> mapping;

    // Update is called once per frame
    void Initialize()
    {
        // build mapping 
        mapping = new Dictionary<SpeedPatternMode, SpeedPattern>();
        foreach (var speedPattern in speedPatterns)
        {
            mapping[speedPattern.mode] = speedPattern;
        }
    }
}
