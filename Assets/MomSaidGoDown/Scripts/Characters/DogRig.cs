using UnityEngine;

namespace MomGame
{
    /// <summary>Procedural gallop / idle for the street dog.</summary>
    public class DogRig : MonoBehaviour
    {
        public Transform body, head, tail;
        public Transform[] legs;
        public float speed;
        float _phase;

        void LateUpdate()
        {
            if (legs == null || legs.Length < 4) return;
            _phase += Time.deltaTime * (2f + speed * 2.2f);
            float amp = Mathf.Clamp01(speed / 6f) * 45f;
            legs[0].localRotation = Quaternion.Euler(Mathf.Sin(_phase) * amp, 0, 0);
            legs[1].localRotation = Quaternion.Euler(Mathf.Sin(_phase + 0.6f) * amp, 0, 0);
            legs[2].localRotation = Quaternion.Euler(Mathf.Sin(_phase + Mathf.PI) * amp, 0, 0);
            legs[3].localRotation = Quaternion.Euler(Mathf.Sin(_phase + Mathf.PI + 0.6f) * amp, 0, 0);
            body.localPosition = new Vector3(0, 0.45f + Mathf.Abs(Mathf.Sin(_phase)) * 0.05f * Mathf.Clamp01(speed / 3f), 0);
            tail.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 12f) * 35f, 0);
            head.localRotation = Quaternion.Euler(Mathf.Sin(_phase * 0.5f) * 5f, 0, 0);
        }
    }
}
