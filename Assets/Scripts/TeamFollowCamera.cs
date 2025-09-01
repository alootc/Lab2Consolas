// TeamFollowCamera.cs
using UnityEngine;

public class TeamFollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 12f, -10f);
    public float followLerp = 10f;

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position + target.TransformVector(offset);
        transform.position = Vector3.Lerp(transform.position, desired, followLerp * Time.deltaTime);
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(target.position - transform.position, Vector3.up), followLerp * Time.deltaTime);
    }
}
