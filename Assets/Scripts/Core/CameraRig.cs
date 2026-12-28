using UnityEngine;

namespace Evo
{
    /// <summary>Follows the player from above. It pulls back as the player grows, and zooms out at every evolution.</summary>
    [RequireComponent(typeof(Camera))]
    public class CameraRig : MonoBehaviour
    {
        public const float Pitch = 62f;
        const float Fov = 38f;

        static CameraRig I;
        Camera cam;
        Vector3 focus;
        float view = 8f, shake;

        public static CameraRig Create(Camera cam)
        {
            I = cam.gameObject.GetComponent<CameraRig>();
            if (I == null) I = cam.gameObject.AddComponent<CameraRig>();
            I.cam = cam;
            cam.fieldOfView = Fov;
            cam.farClipPlane = 400f;
            cam.transform.rotation = Quaternion.Euler(Pitch, 0, 0);
            return I;
        }

        public static void Shake(float amount)
        {
            if (I != null) I.shake = Mathf.Max(I.shake, amount);
        }

        /// <summary>Starts close to the player and eases out, as if the scale of the world had changed.</summary>
        public static void Arrive(bool zoom)
        {
            I.focus = World.Player.Pos;
            I.view = World.View * (zoom ? 0.35f : 1f);
            I.LateUpdate();
        }

        void LateUpdate()
        {
            if (World.Player == null) return;
            float dt = Time.deltaTime;
            float want = World.View;
            // A tall phone screen shows less to the sides, so step back.
            float aspect = Screen.width / (float)Mathf.Max(1, Screen.height);
            if (aspect < 1.2f) want *= Mathf.Lerp(1.6f, 1f, Mathf.InverseLerp(0.45f, 1.2f, aspect));
            view = Mathf.Lerp(view, want, 1f - Mathf.Exp(-1.8f * dt));
            Vector3 lead = World.Player.dead ? Vector3.zero : World.Player.vel * 0.22f;
            focus = Vector3.Lerp(focus, World.Player.Pos + lead, 1f - Mathf.Exp(-5f * dt));
            shake = Mathf.Max(0f, shake - dt * 1.6f);
            float dist = view / Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad);
            Vector3 jitter = Random.insideUnitSphere * (shake * view * 0.06f);
            transform.position = focus - transform.forward * dist + jitter;
        }
    }
}
