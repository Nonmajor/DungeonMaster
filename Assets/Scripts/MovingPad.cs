using UnityEngine;

public class MovingPad : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public float moveSpeed = 1f;

    private void Update()
    {
        // PingPong을 사용하여 startPoint와 endPoint 사이를 왕복합니다.
        transform.position = Vector3.Lerp(startPoint.position, endPoint.position, Mathf.PingPong(Time.time * moveSpeed, 1f));
    }
}