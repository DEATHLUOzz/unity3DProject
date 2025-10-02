using UnityEngine;

public class TestInput : MonoBehaviour
{
    private WaypointWalker walker;

    void Start()
    {
        walker = GetComponent<WaypointWalker>();
    }

    void Update()
    {
        if (walker == null) return;

        // 只有在等待，并且没有在讲解时，才允许输入
        if (walker.IsWaiting() && !walker.IsTalking())
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                Debug.Log("TestInput: Key 1 pressed (listen).");

                int index = walker.GetCurrentIndex();
                if (index >= 0 && index < walker.waypoints.Length)
                {
                    Transform wp = walker.waypoints[index];
                    WaypointAction action = wp.GetComponent<WaypointAction>();
                    if (action != null)
                    {
                        walker.PlayTalk(action);
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                Debug.Log("TestInput: Key 2 pressed (skip).");
                walker.ContinueWalking();
            }
        }
    }
}
