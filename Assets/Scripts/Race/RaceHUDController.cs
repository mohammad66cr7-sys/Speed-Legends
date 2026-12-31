using UnityEngine;
using UnityEngine.UI;

namespace SpeedLegends
{
    public sealed class RaceHUDController : MonoBehaviour
    {
        [SerializeField] private RaceEventController race;
        [SerializeField] private RaceProgressTracker progress;
        private Text status;
        private int countdownValue = 3;

        private void Start()
        {
            var canvas = FindObjectOfType<Canvas>();
            if (canvas == null) return;
            var go = new GameObject("Race Status", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(canvas.transform, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(.35f,.76f); rect.anchorMax = new Vector2(.65f,.9f);
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            status = go.GetComponent<Text>();
            status.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            status.fontSize = 32; status.alignment = TextAnchor.MiddleCenter;
            status.color = Color.white; status.resizeTextForBestFit = true;
            if (race != null) race.CountdownTick += OnCountdownTick;
        }

        private void OnDestroy()
        {
            if (race != null) race.CountdownTick -= OnCountdownTick;
        }

        private void OnCountdownTick(int value) { countdownValue = value; }

        private void Update()
        {
            if (status == null || race == null) return;
            switch (race.State)
            {
                case RaceEventController.RaceState.Ready: status.text = "RACE READY"; break;
                case RaceEventController.RaceState.Countdown: status.text = countdownValue > 0 ? "STARTING  " + countdownValue : "GO!"; break;
                case RaceEventController.RaceState.Racing:
                    status.text = "RACE  " + race.ElapsedSeconds.ToString("0.0") + " s\nCHECKPOINTS " +
                        (progress == null ? "0/3" : progress.NextCheckpoint + "/3");
                    break;
                case RaceEventController.RaceState.Finished:
                    status.text = "FINISH!\nTIME  " + race.ElapsedSeconds.ToString("0.00") + " s";
                    break;
            }
        }
    }
}