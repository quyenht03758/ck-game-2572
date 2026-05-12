using UnityEngine;

public class PathDefinition : MonoBehaviour
{
    public Transform[] listPoint;
    private int startAt = 0;
    private int directionMove = 1;

    public void OnDrawGizmos()
    {
        if (listPoint == null || listPoint.Length < 2) return;
        for (int i = 1; i < listPoint.Length; i++)
        {
            Gizmos.DrawLine(listPoint[i - 1].position, listPoint[i].position);
        }
    }

    public Transform getPointAt(int p)
    {
        return listPoint[p];
    }

    public Transform getNextPoint()
    {
        // Tinh diem ke tiep truoc, kiem tra bien gioi sau
        startAt += directionMove;

        if (startAt >= listPoint.Length - 1)
        {
            startAt = listPoint.Length - 1;
            directionMove = -1;
        }
        else if (startAt <= 0)
        {
            startAt = 0;
            directionMove = 1;
        }

        return listPoint[startAt];
    }
}
