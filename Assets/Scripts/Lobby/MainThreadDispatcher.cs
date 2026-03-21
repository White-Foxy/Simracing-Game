using System;
using System.Collections.Generic;
using UnityEngine;

public class UnityMainThreadDispatcher : MonoBehaviour
{
    static readonly Queue<Action> queue = new Queue<Action>();
    static UnityMainThreadDispatcher instance;

    void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        while (queue.Count > 0)
        {
            queue.Dequeue().Invoke();
        }
    }

    public static void Enqueue(Action action)
    {
        queue.Enqueue(action);
    }
}