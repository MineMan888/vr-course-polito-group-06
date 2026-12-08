using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;

    [Header("Hover Prompt")]
    [SerializeField] private GameObject promptContainer;
    [SerializeField] private TMP_Text promptText;

    [Header("Feedback Prompt")]
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private float duration = 2f;

    private Coroutine feedbackRoutine;

    private void Awake()
    {
        if(promptContainer != null) promptContainer.SetActive(false);
        if(feedbackText != null) feedbackText.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if(interactor != null)
        {
            interactor.FocusChanged += OnFocusChanged;
        }
    }

    private void OnDisable()
    {
        if(interactor != null) interactor.FocusChanged -= OnFocusChanged;
    }

    private void OnFocusChanged(IInteractable target)
    {
        bool hasTarget = target as UnityEngine.Object != null;

        if(promptContainer != null) promptContainer.SetActive(hasTarget);

        if(hasTarget && promptText != null) promptText.text = target.DisplayName;
    }

    public void ShowFeedback(string message)
    {
        if (feedbackText == null) return;

        if(feedbackRoutine != null) StopCoroutine(feedbackRoutine);

        feedbackRoutine = StartCoroutine(ShowFeedbackRoutine(message));
    }

    private IEnumerator ShowFeedbackRoutine(string message)
    {
        feedbackText.text = message;
        feedbackText.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        feedbackText.gameObject.SetActive(false);
        feedbackText.text = null;
    }
}
