using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset = new Vector3(0f, 3f, -5f);
    [SerializeField] private float lookHeight = 1.5f;

    private void LateUpdate()
    {
        if (player == null)
            return;

        transform.position = player.position + offset;
        transform.LookAt(player.position + Vector3.up * lookHeight);
    }
}