using UnityEngine;
using UnityEngine.Events;

namespace SpeedLegends
{
    public sealed class CarSelectionController : MonoBehaviour
    {
        [SerializeField] private VehicleCatalog catalog;
        [SerializeField] private Transform previewAnchor;
        [SerializeField] private SpeedLegendsBootstrap bootstrap;
        [SerializeField] private float previewRotationSpeed = 24f;
        [SerializeField] private UnityEvent<string> onVehicleChanged;

        private GameObject preview;
        private int selectedIndex;
        public VehicleDefinition Selected => catalog == null ? null : catalog.Get(selectedIndex);

        private void Start() => ShowSelected();

        private void Update()
        {
            if (preview != null)
                preview.transform.Rotate(Vector3.up, previewRotationSpeed * Time.deltaTime, Space.World);
        }

        public void NextVehicle()
        {
            if (catalog == null || catalog.Count == 0) return;
            selectedIndex = (selectedIndex + 1) % catalog.Count;
            ShowSelected();
        }

        public void PreviousVehicle()
        {
            if (catalog == null || catalog.Count == 0) return;
            selectedIndex = (selectedIndex - 1 + catalog.Count) % catalog.Count;
            ShowSelected();
        }

        public void SelectVehicle(int index)
        {
            if (catalog == null || catalog.Count == 0) return;
            selectedIndex = Mathf.Clamp(index, 0, catalog.Count - 1);
            ShowSelected();
        }

        public void ConfirmSelection()
        {
            if (Selected != null && bootstrap != null)
                bootstrap.SetSelectedVehicle(Selected.prefab);
        }

        private void ShowSelected()
        {
            VehicleDefinition item = Selected;
            if (item == null || previewAnchor == null) return;
            if (preview != null) Destroy(preview);
            preview = Instantiate(item.prefab, previewAnchor.position, previewAnchor.rotation, previewAnchor);
            preview.name = item.displayName + " Preview";
            foreach (var rb in preview.GetComponentsInChildren<Rigidbody>()) Destroy(rb);
            foreach (var collider in preview.GetComponentsInChildren<Collider>()) Destroy(collider);
            onVehicleChanged?.Invoke(item.displayName);
        }
    }
}