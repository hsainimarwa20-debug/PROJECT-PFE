using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class HandleRotate : MonoBehaviour
{
    public DoorLock door;
    private float rotationThreshold = 30f; // angle pour ouvrir

    void Update()
    {
        float angle = transform.localEulerAngles.x;

        // Corriger angle (Unity va de 0 à 360)
        if (angle > 180) angle -= 360;

        if (angle < -rotationThreshold)
        {
            door.UnlockDoor();
        }
    }
}
