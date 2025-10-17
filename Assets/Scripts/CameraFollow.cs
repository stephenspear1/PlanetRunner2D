using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;

    private void FixedUpdate()
    {
        // Follow target only on the X axis
        transform.position = new Vector3(
            target.position.x + offset.x,   // follow X
            transform.position.y,           // keep current Y
            offset.z                        // maintain depth (usually -10)
        );
    }
}
