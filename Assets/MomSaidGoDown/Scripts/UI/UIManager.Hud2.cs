using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>HUD extras: objective waypoint with distance, rotating minimap, stamina bar, money popups.</summary>
    public partial class UIManager
    {
        RectTransform _waypoint, _minimapRoot, _miniPlayer, _miniTarget, _staminaRoot;
        RtlText _waypointLabel;
        Image _waypointIcon, _staminaFill;
        RawImage _minimapImage;
        Camera _miniCam;
        RenderTexture _miniRT;
        int _lastMoney = int.MinValue;
        float _staminaAlpha;
        const float MiniSize = 300f, MiniWorld = 46f;

        void BuildHudExtras()
        {
            // waypoint (screen-space marker on the objective)
            _waypoint = UIKit.Rect(_hud, "Waypoint");
            _waypoint.sizeDelta = new Vector2(64, 64);
            _waypointIcon = UIKit.Panel(_waypoint, "Icon", UIKit.Gold, false);
            _waypointIcon.sprite = UIKit.Arrow; _waypointIcon.type = Image.Type.Simple;
            UIKit.Place(_waypointIcon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48, 48));
            _waypointIcon.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2, -2);
            _waypointLabel = UIKit.Label(_waypoint, "", 24, Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)_waypointLabel.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0, -4), new Vector2(200, 34));
            _waypoint.gameObject.SetActive(false);

            // stamina bar (above the bag chip)
            _staminaRoot = UIKit.Rect(_hud, "Stamina");
            UIKit.Place(_staminaRoot, new Vector2(0, 0), new Vector2(0, 0), new Vector2(24, 96), new Vector2(460, 22));
            var bg = UIKit.Panel(_staminaRoot, "BG", new Color(0, 0, 0, 0.45f));
            UIKit.Stretch(bg.rectTransform);
            _staminaFill = UIKit.Panel(_staminaRoot, "Fill", UIKit.Green);
            _staminaFill.rectTransform.anchorMin = new Vector2(0, 0); _staminaFill.rectTransform.anchorMax = new Vector2(1, 1);
            _staminaFill.rectTransform.pivot = new Vector2(0, 0.5f);
            _staminaFill.rectTransform.offsetMin = new Vector2(3, 3); _staminaFill.rectTransform.offsetMax = new Vector2(-3, -3);
            var sl = UIKit.Label(_staminaRoot, "نَفَس (Shift)", 16, Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)sl.transform);
            _staminaRoot.gameObject.AddComponent<CanvasGroup>().alpha = 0f;

            // minimap (bottom-right, circular)
            _minimapRoot = UIKit.Rect(_hud, "Minimap");
            UIKit.Place(_minimapRoot, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-24, 24), new Vector2(MiniSize, MiniSize));
            var ring = UIKit.Panel(_minimapRoot, "Ring", UIKit.Gold, false);
            ring.sprite = UIKit.Circle; ring.type = Image.Type.Simple;
            UIKit.Stretch(ring.rectTransform, -6, -6, -6, -6);
            ring.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -5);
            var mask = UIKit.Panel(_minimapRoot, "Mask", Color.white, false);
            mask.sprite = UIKit.Circle; mask.type = Image.Type.Simple;
            UIKit.Stretch(mask.rectTransform);
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var imgRt = UIKit.Rect(mask.transform, "Map");
            UIKit.Stretch(imgRt);
            _minimapImage = imgRt.gameObject.AddComponent<RawImage>();
            _minimapImage.raycastTarget = false;
            _miniTarget = UIKit.Rect(mask.transform, "TargetBlip");
            var tb = _miniTarget.gameObject.AddComponent<Image>();
            tb.sprite = UIKit.Circle; tb.color = UIKit.Red; tb.raycastTarget = false;
            _miniTarget.sizeDelta = new Vector2(22, 22);
            var tbo = _miniTarget.gameObject.AddComponent<Outline>(); tbo.effectColor = Color.white; tbo.effectDistance = new Vector2(2, -2);
            _miniPlayer = UIKit.Rect(_minimapRoot, "PlayerArrow");
            var pa = _miniPlayer.gameObject.AddComponent<Image>();
            pa.sprite = UIKit.Arrow; pa.color = UIKit.Teal; pa.raycastTarget = false;
            _miniPlayer.sizeDelta = new Vector2(30, 30);
            _miniPlayer.gameObject.AddComponent<Outline>().effectColor = Color.white;
            var north = UIKit.Label(_minimapRoot, "خريطة", 18, UIKit.Dark, TextAnchor.MiddleCenter, true);
            UIKit.Place((RectTransform)north.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0, 4), new Vector2(120, 26));
            _minimapRoot.gameObject.SetActive(false);
        }

        void SetupMinimap(bool outdoor)
        {
            if (_miniCam != null) Destroy(_miniCam.gameObject);
            _miniCam = null;
            bool on = outdoor && SaveManager.Settings.minimap;
            _minimapRoot.gameObject.SetActive(on);
            // move the bag/stamina widgets are on the left, so nothing else to shift
            if (!on) return;
            if (_miniRT == null) { _miniRT = new RenderTexture(384, 384, 16) { name = "MinimapRT" }; }
            _minimapImage.texture = _miniRT;
            var go = new GameObject("MinimapCamera");
            _miniCam = go.AddComponent<Camera>();
            _miniCam.orthographic = true;
            _miniCam.orthographicSize = MiniWorld;
            _miniCam.targetTexture = _miniRT;
            _miniCam.clearFlags = CameraClearFlags.SolidColor;
            _miniCam.backgroundColor = Pal.H("#D9C7A3");
            _miniCam.cullingMask = ~((1 << 2) | (1 << 5));
            _miniCam.nearClipPlane = 1f; _miniCam.farClipPlane = 200f;
            _miniCam.depth = -10;
            var data = go.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = false;
            data.renderShadows = false;
            data.requiresDepthTexture = false;
        }

        void UpdateHudExtras()
        {
            var p = PlayerController.Instance;
            var cam = Camera.main;
            bool showHud = InGameplay && p != null && _hud.gameObject.activeSelf && !ModalOpen;

            // stamina
            if (p != null)
            {
                float target = showHud && (p.Stamina < 0.999f) ? 1f : 0f;
                _staminaAlpha = Mathf.MoveTowards(_staminaAlpha, target, Time.unscaledDeltaTime * 3f);
                _staminaRoot.GetComponent<CanvasGroup>().alpha = _staminaAlpha;
                _staminaFill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.02f, p.Stamina), 1);
                _staminaFill.color = p.Exhausted ? Color.Lerp(UIKit.Red, UIKit.Gold, Mathf.PingPong(Time.time * 3f, 1f)) : Color.Lerp(UIKit.Red, UIKit.Green, p.Stamina * 1.4f);
            }

            // waypoint
            var marker = ObjectiveMarker.Instance;
            bool wp = showHud && cam != null && marker != null && marker.Target != null;
            if (wp)
            {
                Vector3 world = marker.WorldPoint;
                float dist = Vector3.Distance(p.transform.position, marker.Target.position);
                wp = dist > 3.5f;
                if (wp)
                {
                    Vector3 sp = cam.WorldToScreenPoint(world);
                    bool behind = sp.z < 0f;
                    if (behind) { sp.x = Screen.width - sp.x; sp.y = Screen.height - sp.y; }
                    Vector2 center = new Vector2(Screen.width, Screen.height) * 0.5f;
                    Vector2 s2 = new Vector2(sp.x, sp.y);
                    float mx = Screen.width * 0.06f, my = Screen.height * 0.1f;
                    float mxR = Screen.width * 0.37f; // keep clear of the objective/list panels on the right
                    bool off = behind || s2.x < mx || s2.x > Screen.width - mxR || s2.y < my || s2.y > Screen.height - my;
                    if (off)
                    {
                        Vector2 d = (s2 - center);
                        if (d.sqrMagnitude < 1f) d = Vector2.down;
                        float halfX = d.x > 0 ? center.x - mxR : center.x - mx;
                        float k = Mathf.Min(halfX / Mathf.Max(1f, Mathf.Abs(d.x)), (center.y - my) / Mathf.Max(1f, Mathf.Abs(d.y)));
                        s2 = center + d * k;
                        _waypointIcon.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f);
                    }
                    else _waypointIcon.rectTransform.localRotation = Quaternion.Euler(0, 0, 180f);
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(_root, s2, null, out Vector2 local);
                    _waypoint.anchoredPosition = Vector2.Lerp(_waypoint.anchoredPosition, local, Time.unscaledDeltaTime * 20f);
                    _waypointLabel.Set(Mathf.RoundToInt(dist) + " م");
                    _waypointIcon.color = Color.Lerp(UIKit.Gold, Color.white, Mathf.PingPong(Time.time * 2f, 0.5f));
                }
            }
            if (_waypoint.gameObject.activeSelf != wp) _waypoint.gameObject.SetActive(wp);
            if (wp && _waypoint.parent == _hud) _waypoint.anchorMin = _waypoint.anchorMax = new Vector2(0.5f, 0.5f);

            // minimap
            if (_miniCam != null && p != null && cam != null)
            {
                float yaw = cam.transform.eulerAngles.y;
                _miniCam.transform.position = p.transform.position + Vector3.up * 90f;
                _miniCam.transform.rotation = Quaternion.Euler(90f, yaw, 0f);
                _miniPlayer.localRotation = Quaternion.Euler(0, 0, yaw - p.transform.eulerAngles.y);
                bool hasT = marker != null && marker.Target != null;
                _miniTarget.gameObject.SetActive(hasT);
                if (hasT)
                {
                    Vector3 rel = marker.Target.position - p.transform.position;
                    rel = Quaternion.Euler(0, -yaw, 0) * rel;
                    Vector2 m = new Vector2(rel.x, rel.z) / MiniWorld * (MiniSize * 0.5f);
                    float max = MiniSize * 0.5f - 14f;
                    if (m.magnitude > max) m = m.normalized * max;
                    _miniTarget.anchoredPosition = m;
                    _miniTarget.localScale = Vector3.one * (1f + Mathf.PingPong(Time.time * 1.5f, 0.35f));
                }
            }

            // money popups
            if (GameManager.Instance != null)
            {
                int money = GameManager.Instance.Run.money;
                if (_lastMoney != int.MinValue && money != _lastMoney && InGameplay)
                {
                    int d = money - _lastMoney;
                    var l = UIKit.Label(_bannerRoot, (d > 0 ? "+" : "") + d + " جنيه", 32, d > 0 ? UIKit.Green : UIKit.Red, TextAnchor.MiddleCenter, true, true);
                    UIKit.Place((RectTransform)l.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(330, -70), new Vector2(220, 44));
                    l.gameObject.AddComponent<UIFloatUp>();
                }
                _lastMoney = money;
            }
        }
    }
}
