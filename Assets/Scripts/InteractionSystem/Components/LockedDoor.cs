using System;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Events;

public class LockedDoor : MonoBehaviour
{
    [SerializeField] private string requiredId = "MainDoorKey";
    [SerializeField] private Transform doorPivot;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 3f;

    [SerializeField] private UnityEvent OnOpened;
    [SerializeField] private UnityEvent OnLocked;

    public event Action Opened;
    private bool isOpen;
    private Quaternion openRotation;
    private Quaternion closedRotation;

    private void Awake()
    {
        if(doorPivot == null) doorPivot = transform;
        closedRotation = doorPivot.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, -openAngle, 0f);
    }

    // Update is called once per frame
    private void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;
        doorPivot.localRotation = Quaternion.Slerp(doorPivot.localRotation, target, Time.deltaTime * openSpeed);
    }

    public void TryOpen(GameObject interactor)
    {
        if(isOpen) return;

        if(interactor.TryGetComponent(out PlayerInventory inventory) && inventory.HasKey(requiredId))
        {
            isOpen = true;
            Debug.Log("Porta aperta");
            OnOpened?.Invoke();
            Opened?.Invoke();
        }
        else
        {
            Debug.Log("Porta chiusa. Serve la chiave");
            OnLocked?.Invoke();
        }
    }
}
