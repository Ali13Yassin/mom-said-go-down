using UnityEngine;

namespace MomGame
{
    /// <summary>Floating, bobbing arrow above the current objective target.</summary>
    public class ObjectiveMarker : MonoBehaviour
    {
        public static ObjectiveMarker Instance { get; private set; }
        Transform _target;
        public Transform Target => _target;
        public Vector3 WorldPoint => _target != null ? _target.position + _offset : Vector3.zero;
        Vector3 _offset = new Vector3(0, 2.6f, 0);
        GameObject _visual;

        public static ObjectiveMarker Create()
        {
            var go = new GameObject("ObjectiveMarker");
            var m = go.AddComponent<ObjectiveMarker>();
            m._visual = new GameObject("Visual");
            m._visual.transform.SetParent(go.transform, false);
            var mat = MaterialLibrary.Emissive(Pal.Gold, 1.6f);
            WorldKit.Box(m._visual.transform, "Shaft", new Vector3(0, 0.35f, 0), new Vector3(0.12f, 0.4f, 0.12f), mat, false);
            WorldKit.Box(m._visual.transform, "HeadA", new Vector3(-0.09f, 0.08f, 0), new Vector3(0.1f, 0.32f, 0.12f), mat, false, Quaternion.Euler(0, 0, 40));
            WorldKit.Box(m._visual.transform, "HeadB", new Vector3(0.09f, 0.08f, 0), new Vector3(0.1f, 0.32f, 0.12f), mat, false, Quaternion.Euler(0, 0, -40));
            m._visual.SetActive(false);
            return m;
        }

        void Awake() { Instance = this; }

        public void SetTarget(Transform t, float height = 2.6f)
        {
            _target = t;
            _offset = new Vector3(0, height, 0);
            if (_visual != null) _visual.SetActive(t != null);
        }

        public void SetTarget(string interactableId, float height = 2.6f)
        {
            var i = Interactable.Find(interactableId);
            SetTarget(i != null ? i.transform : null, height);
        }

        void LateUpdate()
        {
            if (_target == null) { if (_visual != null && _visual.activeSelf) _visual.SetActive(false); return; }
            transform.position = _target.position + _offset + Vector3.up * Mathf.Sin(Time.time * 3f) * 0.15f;
            transform.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);
        }
    }
}
