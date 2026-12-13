
using UnityEngine;

public class FacePlayer : MonoBehaviour
{
    private Camera arCamera;

    void Start()
    {
        arCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (arCamera == null)
            return;

        Vector3 direction = arCamera.transform.position - transform.position;

        // Keep the canvas upright.
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation =
                Quaternion.LookRotation(direction) *
                Quaternion.Euler(0, 180, 0);
        }
    }
}
