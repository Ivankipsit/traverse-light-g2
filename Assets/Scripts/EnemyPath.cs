using UnityEngine;

namespace TraverseLight
{
    /// <summary>
    /// Ordered waypoints enemies walk from start to goal.
    /// </summary>
    public class EnemyPath : MonoBehaviour
    {
        public Vector3[] Waypoints = System.Array.Empty<Vector3>();

        public Vector3 GetWaypoint(int index)
        {
            return Waypoints[Mathf.Clamp(index, 0, Waypoints.Length - 1)];
        }

        public bool IsLast(int index) => index >= Waypoints.Length - 1;

        public void DrawAsLine(Color color, float width = 0.08f)
        {
            var line = gameObject.GetComponent<LineRenderer>();
            if (line == null)
            {
                line = gameObject.AddComponent<LineRenderer>();
            }

            line.positionCount = Waypoints.Length;
            line.SetPositions(Waypoints);
            line.startWidth = width;
            line.endWidth = width;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = color;
            line.endColor = color;
            line.sortingOrder = -5;
            line.useWorldSpace = true;
        }
    }
}
