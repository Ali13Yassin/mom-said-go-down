using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MomGame
{
    /// <summary>Hover / press "juice" for buttons: scales up on hover, squashes on press.</summary>
    public class UIButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        float _target = 1f;
        public void OnPointerEnter(PointerEventData e) { _target = 1.05f; AudioManager.Play("click", 0.15f, 1.6f); }
        public void OnPointerExit(PointerEventData e) { _target = 1f; }
        public void OnPointerDown(PointerEventData e) { _target = 0.95f; }
        public void OnPointerUp(PointerEventData e) { _target = 1.05f; }
        void OnDisable() { _target = 1f; transform.localScale = Vector3.one; }
        void Update()
        {
            float s = Mathf.Lerp(transform.localScale.x, _target, Time.unscaledDeltaTime * 18f);
            transform.localScale = new Vector3(s, s, 1f);
        }
    }

    /// <summary>Pop-in animation for windows (scale + fade), unscaled so it works while paused.</summary>
    public class UIPopIn : MonoBehaviour
    {
        IEnumerator Start()
        {
            var cg = gameObject.GetComponent<CanvasGroup>();
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
            for (float t = 0; t < 0.18f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.18f;
                float s = Mathf.Lerp(0.85f, 1f, 1f - (1f - k) * (1f - k));
                transform.localScale = new Vector3(s, s, 1f);
                cg.alpha = k;
                yield return null;
            }
            transform.localScale = Vector3.one;
            cg.alpha = 1f;
        }
    }

    /// <summary>Floating text that drifts up and fades (money changes, "+objective").</summary>
    public class UIFloatUp : MonoBehaviour
    {
        public float duration = 1.4f, rise = 70f;
        IEnumerator Start()
        {
            var rt = (RectTransform)transform;
            var cg = gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            Vector2 p0 = rt.anchoredPosition;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                rt.anchoredPosition = p0 + Vector2.up * rise * (1f - (1f - k) * (1f - k));
                cg.alpha = k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.4f;
                float s = k < 0.12f ? Mathf.Lerp(1.5f, 1f, k / 0.12f) : 1f;
                rt.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
