using UnityEngine;

namespace SpeedLegends
{
    public sealed class VehicleCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private Vector3[] offsets =
        {
            new Vector3(0f, 4.2f, -8f),
            new Vector3(0f, 2.6f, -5f),
            new Vector3(0f, 3.5f, 7f),
            new Vector3(0f, 1.25f, 0.45f)
        };
        [SerializeField] private float positionSmooth = 7f;
        [SerializeField] private float rotationSmooth = 8f;
        private int cameraIndex;

        public int CameraIndex => cameraIndex;

        private void LateUpdate()
        {
            if (target == null || controlledCamera == null || offsets.Length == 0) return;
            Vector3 desiredPosition = target.TransformPoint(offsets[cameraIndex]);
            controlledCamera.transform.position = Vector3.Lerp(
                controlledCamera.transform.position, desiredPosition, positionSmooth * Time.deltaTime);

            Vector3 lookPoint = target.position + target.forward * (cameraIndex == 2 ? -2f : 5f)
                                + Vector3.up * (cameraIndex == 3 ? 0.1f : 1.1f);
            Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - controlledCamera.transform.position, Vector3.up);
            controlledCamera.transform.rotation = Quaternion.Slerp(
                controlledCamera.transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
        }

        public void NextCamera()
        {
            if (offsets.Length > 0) cameraIndex = (cameraIndex + 1) % offsets.Length;
        }

        public void SetTarget(Transform value) => target = value;
    }
}
