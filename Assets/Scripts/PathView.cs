using UnityEngine;

public class PathView : MonoBehaviour
{
    [SerializeField]
    private Transform[] waypoints;

    public Transform[] Waypoints => waypoints;

    public float PathLength
    {
        get
        {
            float length = 0f;

            for (int i = 0; i < waypoints.Length - 1; i++)
            {
                length += Vector3.Distance(
                    waypoints[i].position,
                    waypoints[i + 1].position
                );
            }

            return length;
        }
    }

    public Vector3 GetPositionAtDistance(float distance)
    {
        if (waypoints == null || waypoints.Length == 0)
            return Vector3.zero;

        distance = Mathf.Clamp(distance, 0f, PathLength);

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            float segmentLength = Vector3.Distance(
                waypoints[i].position,
                waypoints[i + 1].position
            );

            if (distance <= segmentLength)
            {
                float t = distance / segmentLength;

                return Vector3.Lerp(
                    waypoints[i].position,
                    waypoints[i + 1].position,
                    t
                );
            }

            distance -= segmentLength;
        }

        return waypoints[waypoints.Length - 1].position;
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null)
            return;

        Gizmos.color = Color.green;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
                continue;

            Gizmos.DrawSphere(waypoints[i].position, 0.15f);

            if (i < waypoints.Length - 1 &&
                waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(
                    waypoints[i].position,
                    waypoints[i + 1].position
                );
            }
        }
    }
}