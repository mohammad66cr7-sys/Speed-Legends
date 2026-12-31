using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace SpeedLegends
{
    public sealed class RaceEventController : MonoBehaviour
    {
        public enum RaceState { Ready, Countdown, Racing, Finished }

        [SerializeField, Min(1f)] private float countdownSeconds = 3f;
        [SerializeField] private UnityEvent onRaceStarted;
        [SerializeField] private UnityEvent onRaceFinished;

        public RaceState State { get; private set; } = RaceState.Ready;
        public float ElapsedSeconds { get; private set; }
        public event Action<int> CountdownTick;

        private void Awake()
        {
            countdownSeconds = Mathf.Max(1f, countdownSeconds);
        }

        public void BeginRace()
        {
            if (State == RaceState.Countdown || State == RaceState.Racing) return;
            StopAllCoroutines();
            StartCoroutine(CountdownRoutine());
        }

        private IEnumerator CountdownRoutine()
        {
            State = RaceState.Countdown;
            int count = Mathf.CeilToInt(countdownSeconds);
            while (count > 0)
            {
                CountdownTick?.Invoke(count);
                yield return new WaitForSeconds(1f);
                count--;
            }

            CountdownTick?.Invoke(0);
            ElapsedSeconds = 0f;
            State = RaceState.Racing;
            onRaceStarted?.Invoke();
        }

        private void Update()
        {
            if (State == RaceState.Racing)
                ElapsedSeconds += Time.deltaTime;
        }

        public void FinishRace()
        {
            if (State != RaceState.Racing) return;
            State = RaceState.Finished;
            onRaceFinished?.Invoke();
        }

        public void ResetRace()
        {
            StopAllCoroutines();
            State = RaceState.Ready;
            ElapsedSeconds = 0f;
        }
    }
}