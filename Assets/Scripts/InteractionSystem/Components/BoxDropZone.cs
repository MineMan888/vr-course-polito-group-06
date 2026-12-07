using System;
using UnityEngine;
using UnityEngine.Events;

public class BoxDropZone : MonoBehaviour
{
    [SerializeField] private Transform[] placePoints;
    [SerializeField] private bool allowPickUpAgain = false;

    [SerializeField] private UnityEvent onBoxPlaced;
    [SerializeField] private UnityEvent onNoBoxHeld;

    public event Action<int> BoxPlaced;
    private int placedCount = 0;

    public void PlaceBox(GameObject interactor)
    {
        if(!interactor.TryGetComponent(out PlayerCarry carry) || !carry.IsHoldingBox)
        {
            Debug.Log("Non hai casse da poggiare");
            onNoBoxHeld?.Invoke();
            return;
        }

        if(placePoints != null && placePoints.Length > 0 && placedCount >= placePoints.Length)
        {
            Debug.Log("La zone è piena!");
            return;
        }

        BoxPickUp box = carry.ReleaseBox();
        Transform target = (placePoints != null && placePoints.Length > 0)
            ? placePoints[placedCount]
            : transform;

        box.PlaceAt(target, allowPickUpAgain);
        placedCount++;

        Debug.Log($"Cassa poggiata! Totale{placedCount}");
        onBoxPlaced?.Invoke();
        BoxPlaced?.Invoke(placedCount);
    }
}