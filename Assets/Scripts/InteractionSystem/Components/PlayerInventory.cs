using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private readonly HashSet<string> keys = new();

    public event Action<string> KeyAdded;

    public void AddKey(string keyId)
    {
        if (keys.Add(keyId))
        {
            Debug.Log($"Chiave raccolta: {keyId}");
            KeyAdded?.Invoke(keyId);
        }
    }

    public bool HasKey(string keyId) => keys.Contains(keyId);
}