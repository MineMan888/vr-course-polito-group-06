using System;
using UnityEngine;
using UnityEngine.Events;

public class BoxDropZone : MonoBehaviour
{
    [SerializeField] private Transform[] placePoints;
    [SerializeField] private bool allowPickUpAgain = false;

    [SerializeField] private UnityEvent onBoxPlaced;
    [SerializeField] private UnityEvent onNoBoxHeld;
    [SerializeField] private UnityEvent onBoxCompleted;

    public event Action<int> BoxPlaced;
    private int placedCount = 0;

    public void PlaceBox(GameObject interactor)
    {
        if(!interactor.TryGetComponent(out PlayerCarry carry) || carry.CurrentItem is not BoxPickUp)
        {
            Debug.Log("Non hai casse da poggiare");
            onNoBoxHeld?.Invoke();
            return;
        }

        BoxPickUp box = (BoxPickUp) carry.ReleaseItem();
        Transform target = (placePoints != null && placePoints.Length > 0)
            ? placePoints[placedCount]
            : transform;

        box.PlaceAt(target, allowPickUpAgain);
        placedCount++;

        if(placePoints != null && placePoints.Length > 0 && placedCount >= placePoints.Length)
        {
            if(TryGetComponent(out Interactable zoneInteractable)) zoneInteractable.SetEnabled(false);
            onBoxCompleted?.Invoke();
            return;
        }

        Debug.Log($"Cassa poggiata! Totale {placedCount}");
        onBoxPlaced?.Invoke();
        BoxPlaced?.Invoke(placedCount);
    }
}