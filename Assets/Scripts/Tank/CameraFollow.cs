using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;        
    public Vector3 offset = new Vector3(0f, 5f, -8f);
    public float smoothSpeed = 0.125f; 

    void LateUpdate()
    {
        if (target == null) return;


        Vector3 desiredPosition = target.position + target.transform.TransformDirection(offset);

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        transform.LookAt(target.position + target.forward * 5f);
    }
}
