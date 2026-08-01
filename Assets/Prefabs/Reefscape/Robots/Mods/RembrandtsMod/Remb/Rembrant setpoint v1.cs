using UnityEngine;

namespace Prefabs.Reefscape.Robots.Mods._4481.Remb
{
    [CreateAssetMenu(fileName = "Setpoint 1", menuName = "Robot/Rembrant Setpoint v1", order = 1)]
    public class Rembrantsetpointv1 : ScriptableObject
    {
        [Tooltip("Inches")] public float elevatorHeight;
        [Tooltip("Degree")] public float armAngle;
        [Tooltip("Degree")] public float climbTopAngle;
        [Tooltip("Degree")] public float climbBottomAngle;

    }
}