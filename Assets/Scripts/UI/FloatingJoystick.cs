using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Evo
{
    /// <summary>
    /// One-thumb control: press anywhere on the play area and the stick appears under the thumb.
    /// Also works with a mouse drag. GameManager adds Value to the move action.
    /// </summary>
    public class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public static Vector2 Value { get; private set; }

        const float Radius = 85f;
        const float DeadZone = 0.12f;
        RectTransform area, ring, knob;
        int pointer = NoPointer;
        const int NoPointer = int.MinValue;

        public static FloatingJoystick Create(Transform canvas)
        {
            var rt = UIKit.Rect(canvas, "Joystick");
            UIKit.Stretch(rt);
            var hit = rt.gameObject.AddComponent<Image>();   // invisible, only catches touches
            hit.color = Color.clear;
            var j = rt.gameObject.AddComponent<FloatingJoystick>();
            j.area = rt;
            j.ring = Disc(rt, Radius * 2f, new Color(1, 1, 1, 0.18f));
            j.knob = Disc(j.ring, 74f, new Color(1, 1, 1, 0.65f));
            j.ring.gameObject.SetActive(false);
            return j;
        }

        static RectTransform Disc(Transform parent, float size, Color c)
        {
            var rt = UIKit.Rect(parent, "Disc");
            UIKit.Place(rt, Vector2.one * 0.5f, Vector2.zero, Vector2.one * size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = UIKit.Circle;
            img.color = c;
            img.raycastTarget = false;
            return rt;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (pointer != NoPointer) return;
            pointer = e.pointerId;
            ring.gameObject.SetActive(true);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, null, out var p);
            ring.anchoredPosition = p;
            knob.anchoredPosition = Vector2.zero;
        }

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId != pointer) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, null, out var p);
            Vector2 d = p - ring.anchoredPosition;
            // The base trails behind a long drag, so reversing direction is instant.
            if (d.magnitude > Radius)
            {
                ring.anchoredPosition = p - d.normalized * Radius;
                d = d.normalized * Radius;
            }
            knob.anchoredPosition = d;
            Vector2 v = d / Radius;
            // Any push past the dead zone quickly reaches full speed.
            Value = v.magnitude < DeadZone ? Vector2.zero : v.normalized * Mathf.Clamp01(v.magnitude * 1.6f);
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == pointer) Release();
        }

        void OnDisable() => Release();

        void OnApplicationFocus(bool focus)
        {
            if (!focus) Release();
        }

        void Release()
        {
            pointer = NoPointer;
            Value = Vector2.zero;
            if (ring != null) ring.gameObject.SetActive(false);
        }
    }
}
