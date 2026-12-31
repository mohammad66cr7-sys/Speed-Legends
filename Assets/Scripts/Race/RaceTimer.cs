using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public sealed class RaceTimer : MonoBehaviour
{
    [SerializeField, Min(1)] private int countdownSeconds = 3;
    public UnityEvent onRaceStarted;
    public UnityEvent onRaceFinished;
    public float Elapsed { get; private set; }
    public bool IsRunning { get; private set; }

    public void BeginRace()
    {
        StopAllCoroutines();
        Elapsed = 0f;
        IsRunning = false;
        StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        yield return new WaitForSeconds(countdownSeconds);
        IsRunning = true;
        onRaceStarted?.Invoke();
    }

    private void Update() { if (IsRunning) Elapsed += Time.deltaTime; }

    public void FinishRace()
    {
        if (!IsRunning) return;
        IsRunning = false;
        onRaceFinished?.Invoke();
    }

    public void ResetRace()
    {
        StopAllCoroutines();
        IsRunning = false;
        Elapsed = 0f;
    }
}