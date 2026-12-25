using UnityEngine;

[DisallowMultipleComponent]
public sealed class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 offset;

    [Header("Follow")]
    [SerializeField, Min(0f)] private float smoothTime = 0.12f;

    Vector2 velocity;

    Vector2 TargetPosition => (Vector2)target.position + offset;

    void Awake()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        SnapToTarget();
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector2 current = transform.position;
        Vector2 next = smoothTime <= 0f
            ? TargetPosition
            : Vector2.SmoothDamp(current, TargetPosition, ref velocity, smoothTime, Mathf.Infinity, Time.deltaTime);

        transform.position = new Vector3(next.x, next.y, transform.position.z);
    }

    void SnapToTarget()
    {
        if (target == null) return;

        Vector2 position = TargetPosition;
        transform.position = new Vector3(position.x, position.y, transform.position.z);
        velocity = Vector2.zero;
    }
}
