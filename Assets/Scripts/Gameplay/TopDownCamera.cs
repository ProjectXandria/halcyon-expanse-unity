using UnityEngine;

namespace Halcyon.Gameplay
{
    public class TopDownCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 9f, -6.5f);
        public float followLerp = 8f;
        public float lookHeight = 1.2f;

        void LateUpdate()
        {
            if (target == null) return;
            Vector3 want = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, want, followLerp * Time.deltaTime);
            Vector3 lookAt = target.position + Vector3.up * lookHeight;
            transform.rotation = Quaternion.LookRotation(lookAt - transform.position);
        }
    }
}
