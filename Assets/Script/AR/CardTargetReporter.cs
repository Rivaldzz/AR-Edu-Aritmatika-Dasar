using UnityEngine;
using Vuforia;

public class CardTargetReporter : MonoBehaviour
{
    [Header("Manager Reference")]
    [SerializeField]
    private CardTrackingManager cardManager;

    private ObserverBehaviour observer;
    private bool isTracked;

    private string CardName => gameObject.name;

    private void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();

        if (observer == null)
        {
            Debug.LogError(
                $"ObserverBehaviour tidak ditemukan: {CardName}"
            );
        }
    }

    private void OnEnable()
    {
        if (observer != null)
        {
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

    private void OnDisable()
    {
        if (observer != null)
        {
            observer.OnTargetStatusChanged -= OnTargetStatusChanged;
        }

        if (isTracked && cardManager != null)
        {
            cardManager.RemoveCard(CardName);
        }

        isTracked = false;
    }

    private void OnTargetStatusChanged(
        ObserverBehaviour behaviour,
        TargetStatus status)
    {
        bool currentlyTracked =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        if (isTracked == currentlyTracked)
        {
            return;
        }

        isTracked = currentlyTracked;

        if (isTracked)
        {
            Debug.Log($"Kartu terdeteksi: {CardName}");
        }
        else
        {
            Debug.Log($"Kartu hilang: {CardName}");

            if (cardManager != null)
            {
                cardManager.RemoveCard(CardName);
            }
        }
    }

    private void Update()
    {
        if (isTracked && cardManager != null)
        {
            cardManager.UpdateCard(
                CardName,
                transform.position
            );
        }
    }
}
