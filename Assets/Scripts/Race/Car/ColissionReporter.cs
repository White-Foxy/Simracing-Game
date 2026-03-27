using UnityEngine;
using System;

public class CollisionReporter : MonoBehaviour
{
    public event Action<Collision> OnCollisionEnterEvent;

    void OnCollisionEnter(Collision collision)
    {
        OnCollisionEnterEvent?.Invoke(collision);
    }
}