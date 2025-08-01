using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallController : MonoBehaviour
{
    public SpeedPatternConfig config;
    public SpeedPattern currentPattern;
    public float speed;

    private void Update()
    {
        transform.position += currentPattern.GetMovementDiff(ref speed);
    }
}
