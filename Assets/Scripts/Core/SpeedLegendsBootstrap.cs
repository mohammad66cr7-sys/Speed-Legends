using UnityEngine;

namespace SpeedLegends
{
    public sealed class SpeedLegendsBootstrap : MonoBehaviour
    {
        [SerializeField] private GameObject playerVehiclePrefab;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private VehicleCameraRig cameraRig;
        private GameObject spawnedVehicle;

        public void SetSelectedVehicle(GameObject prefab)
        {
            if (prefab == null) return;
            playerVehiclePrefab = prefab;
            if (spawnedVehicle != null) StartFreeDrive();
        }

        public void StartFreeDrive()
        {
            if (playerVehiclePrefab == null || spawnPoint == null)
            {
                Debug.LogError("Speed Legends: assign a vehicle prefab and spawn point in the scene.");
                return;
            }
            if (spawnedVehicle != null) Destroy(spawnedVehicle);
            spawnedVehicle = Instantiate(playerVehiclePrefab, spawnPoint.position, spawnPoint.rotation);
            if (cameraRig != null) cameraRig.SetTarget(spawnedVehicle.transform);
        }

        public MobileButtonInput CurrentMobileInput => spawnedVehicle == null ? null : spawnedVehicle.GetComponent<MobileButtonInput>();
        public float CurrentSpeedKph => spawnedVehicle == null ? 0f : (spawnedVehicle.GetComponent<ArcadeVehicleController>()?.SpeedKph ?? 0f);
        public float CurrentNitroEnergy01 => spawnedVehicle == null ? 0f : (spawnedVehicle.GetComponent<NitroController>()?.Energy01 ?? 0f);
        public bool CurrentNitroBoosting => spawnedVehicle != null && spawnedVehicle.GetComponent<NitroController>() != null && spawnedVehicle.GetComponent<NitroController>().IsBoosting;

        public void RestartDrive() => StartFreeDrive();
        public void ExitGame() => Application.Quit();
    }
}