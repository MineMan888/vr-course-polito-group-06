using System;
using UnityEngine;
using UnityEngine.Events;

public class GrapeTrigger : MonoBehaviour
{
    [SerializeField] private UnityEvent onGrapeDelivered;
    private event Action GrapeDelivered;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnTriggerEnter(Collider other)
    {
        if(!other.TryGetComponent(out GrapeBunch grape) || !grape.GetThrown) return;
        onGrapeDelivered?.Invoke();
        GrapeDelivered?.Invoke();
        grape.Consume();
    }
}
