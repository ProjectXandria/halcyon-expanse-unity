using UnityEngine;

namespace Halcyon.Gameplay
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 6f;
        public float gravity = -18f;
        CharacterController cc;
        float vy;

        void Awake() { cc = GetComponent<CharacterController>(); }

        void Update()
        {
            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            input = Vector3.ClampMagnitude(input, 1f);

            Transform cam = Camera.main != null ? Camera.main.transform : null;
            Vector3 camF = cam != null ? cam.forward : Vector3.forward;
            Vector3 camR = cam != null ? cam.right : Vector3.right;
            camF.y = 0f; camF.Normalize();
            camR.y = 0f; camR.Normalize();
            Vector3 dir = camF * input.z + camR * input.x;

            if (cc.isGrounded) vy = -2f;
            vy += gravity * Time.deltaTime;

            Vector3 move = dir * moveSpeed;
            move.y = vy;
            cc.Move(move * Time.deltaTime);

            if (dir.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(dir),
                    10f * Time.deltaTime);
            }
        }
    }
}
