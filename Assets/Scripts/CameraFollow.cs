using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    void LateUpdate()
    {
        if (player == null) return;

        // Follow only Y
        transform.position = new Vector3(0, player.position.y, -10f);
    }
}