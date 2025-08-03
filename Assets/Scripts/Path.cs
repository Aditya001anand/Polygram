using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
    // A list to hold all the points in our path
    public List<Transform> waypoints = new List<Transform>();

    // This is a special Unity function that draws gizmos in the Scene view.
    // It helps us visualize the path without having to run the game.
    private void OnDrawGizmos()
    {
        // Make sure we have at least two points to draw a line
        if (waypoints == null || waypoints.Count < 2)
        {
            return;
        }

        // Set the color of our path line
        Gizmos.color = Color.cyan;

        // Loop through all the waypoints and draw a line between them
        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            if (waypoints[i] != null && waypoints[i+1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i+1].position);
            }
        }
    }
}