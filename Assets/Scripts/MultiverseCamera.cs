using UnityEngine;

namespace MultiverseWorld
{
    public sealed class MultiverseCamera : MonoBehaviour
    {
        public Transform target;
        public float distance = 6f;
        private float yaw;
        private float pitch = 18f;

        public void AddTouchLook(float horizontal, float vertical) { yaw += horizontal; pitch = Mathf.Clamp(pitch - vertical, -12f, 65f); }

        private void LateUpdate()
        {
            if (!target) return;
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                yaw += Input.GetAxis("Mouse X") * 3.2f;
                pitch -= Input.GetAxis("Mouse Y") * 2.2f;
            }
            distance = Mathf.Clamp(distance - Input.mouseScrollDelta.y, 2.5f, 12f);
            pitch = Mathf.Clamp(pitch, -12f, 65f);
            var rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position + Vector3.up * 1.55f;
            transform.position = focus - rotation * Vector3.forward * distance;
            transform.rotation = rotation;
        }
    }
}