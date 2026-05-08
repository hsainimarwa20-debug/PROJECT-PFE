using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorLock : MonoBehaviour
{
    public HingeJoint hinge;
    private JointLimits lockedLimits;
    private JointLimits unlockedLimits;

    private bool isUnlocked = false;

    void Start()
    {
        // Limites fermées (porte bloquée)
        lockedLimits = hinge.limits;
        lockedLimits.min = 0;
        lockedLimits.max = 0;

        // Limites ouvertes
        unlockedLimits = hinge.limits;
        unlockedLimits.min = 0;
        unlockedLimits.max = 90;

        hinge.limits = lockedLimits;
        hinge.useLimits = true;
    }

    public void UnlockDoor()
    {
        if (!isUnlocked)
        {
            isUnlocked = true;
            hinge.limits = unlockedLimits;
        }
    }
}

