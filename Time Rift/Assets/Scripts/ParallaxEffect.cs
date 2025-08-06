using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    private Vector3 startPosition;
    private Vector3 cameraStartPosition;
    private Camera cam;

    [Range(0f, 1f)]
    public float parallaxSpeed = 0.5f; // 0 = no movement, 1 = moves with camera

    [Header("Optional: Follow Specific Transform")]
    public Transform followTarget; // Can be player or camera

    void Start()
    {
        cam = Camera.main;

        // If no specific target is set, follow the main camera
        if (followTarget == null && cam != null)
        {
            followTarget = cam.transform;
        }

        // Store starting positions
        startPosition = transform.position;
        if (followTarget != null)
            cameraStartPosition = followTarget.position;
    }

    void LateUpdate()
    {
        if (followTarget == null) return;

        // Move the background by a fraction of the camera/player's movement from its own starting position
        Vector3 cameraDelta = followTarget.position - cameraStartPosition;
        transform.position = startPosition + cameraDelta * parallaxSpeed;
    }
}
