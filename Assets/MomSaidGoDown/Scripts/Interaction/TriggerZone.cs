using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Raises "enter:&lt;id&gt;" / "exit:&lt;id&gt;" when the player's position enters the box.
    /// Uses a bounds check (not physics callbacks) so teleports and the CharacterController both work.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class TriggerZone : MonoBehaviour
    {
        public string id;
        public bool oneShot = true;
        BoxCollider _box;
        bool _inside, _fired;

        void Awake()
        {
            _box = GetComponent<BoxCollider>();
            _box.isTrigger = true;
        }

        public bool Contains(Vector3 worldPos)
        {
            Vector3 local = transform.InverseTransformPoint(worldPos) - _box.center;
            Vector3 h = _box.size * 0.5f;
            return Mathf.Abs(local.x) <= h.x && Mathf.Abs(local.y) <= h.y && Mathf.Abs(local.z) <= h.z;
        }

        void Update()
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            bool inside = Contains(p.transform.position + Vector3.up * 0.5f);
            if (inside && !_inside)
            {
                if (!(oneShot && _fired))
                {
                    _fired = true;
                    GameEvents.Raise("enter:" + id);
                }
            }
            else if (!inside && _inside) GameEvents.Raise("exit:" + id);
            _inside = inside;
        }

        public void ResetTrigger() { _fired = false; _inside = false; }
    }
}
