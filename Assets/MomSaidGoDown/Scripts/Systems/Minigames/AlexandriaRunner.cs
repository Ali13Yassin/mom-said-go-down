using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Quest 5 — «مشوار إسكندرية في ٦٠ ثانية»
    /// Dedicated Out-of-Bounds 3D Subway Surfers-style runner along the Alexandria Corniche & Yellow Trams.
    /// Zero scene-loading hitch: spawned at (900, 0, 0) and toggled via ModeSwitchManager.
    /// </summary>
    public class AlexandriaRunner : MonoBehaviour
    {
        public GameObject arenaRoot;
        public float duration = 32f;
        public float laneWidth = 3.2f;
        public float forwardSpeed = 16f;

        bool _running;
        int _lane; // -1, 0, +1
        float _vy, _yOffset, _elapsed;
        int _kibdaCollected, _hits;
        float _laneCd, _invuln;
        readonly List<GameObject> _obstacles = new List<GameObject>();
        readonly List<GameObject> _pickups = new List<GameObject>();
        GameObject _playerProxy;
        Camera _savedCam;
        Vector3 _origin;

        public void Launch(Vector3 arenaOrigin)
        {
            if (_running) return;
            _origin = arenaOrigin;
            StartCoroutine(RunRoutine());
        }

        IEnumerator RunRoutine()
        {
            _running = true;
            _lane = 0; _yOffset = 0f; _vy = 0f; _elapsed = 0f; _kibdaCollected = 0; _hits = 0; _invuln = 0f;

            // Lock normal movement & camera while the runner controls the player proxy
            var gm = GameManager.Instance;
            gm?.Lock(this);
            var mainCam = Camera.main;
            var camCtrl = CameraController.Instance;
            if (camCtrl != null) camCtrl.enabled = false;

            if (arenaRoot != null) arenaRoot.SetActive(true);
            SpawnTrackProps();

            var p = PlayerController.Instance;
            if (p != null)
            {
                var cc = p.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                _playerProxy = p.gameObject;
            }

            UIManager.ComicPop("ترام إسكندرية السريع!", Pal.H("#00ACC1"));
            UIManager.MamaToast("اجمع الكبدة وارجع قبل ما التلاجة تقفل!", null);
            UIManager.Toast($"التحكم: حارات {GameInput.Glyph("move")}  |  نُط {GameInput.Glyph("jump")}  |  سرعة {GameInput.Glyph("run")}", UIKit.Gold, 4.5f);
            AudioManager.PushMusic("music_alexandria");
            AudioManager.Play("whoosh", 0.9f);

            while (_elapsed < duration)
            {
                float dt = Time.deltaTime;
                _elapsed += dt;
                if (_invuln > 0f) _invuln -= dt;
                if (_laneCd > 0f) _laneCd -= dt;

                // Crisp lane flicks (LS / A-D)
                float hx = GameInput.Move.x;
                if (_laneCd <= 0f && Mathf.Abs(hx) > 0.55f)
                {
                    _lane = Mathf.Clamp(_lane + (hx > 0 ? 1 : -1), -1, 1);
                    _laneCd = 0.22f;
                    AudioManager.Play("whoosh", 0.35f, 1.4f);
                }

                // Jump (Space / A)
                if (GameInput.JumpPressed && _yOffset <= 0.02f)
                {
                    _vy = 11.5f;
                    AudioManager.Play("jump", 0.7f);
                }
                _vy -= 30f * dt;
                _yOffset = Mathf.Max(0f, _yOffset + _vy * dt);
                if (_yOffset <= 0f && _vy < 0f) _vy = 0f;

                float dashMul = GameInput.Run ? 1.35f : 1f;
                float zProg = _elapsed * forwardSpeed * dashMul;
                float targetX = _origin.x + _lane * laneWidth;

                if (_playerProxy != null)
                {
                    Vector3 cur = _playerProxy.transform.position;
                    float nx = Mathf.Lerp(cur.x, targetX, dt * 15f);
                    _playerProxy.transform.position = new Vector3(nx, _origin.y + 0.1f + _yOffset, _origin.z + zProg);
                    _playerProxy.transform.rotation = Quaternion.identity;
                    var rig = _playerProxy.GetComponent<PlayerController>()?.rig;
                    if (rig != null) { rig.speed = forwardSpeed * dashMul * 0.5f; rig.grounded = _yOffset <= 0.05f; }
                }

                if (mainCam != null && _playerProxy != null)
                {
                    Vector3 desired = _playerProxy.transform.position + new Vector3(0f, 4.4f, -8.5f);
                    mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, desired, dt * 10f);
                    mainCam.transform.LookAt(_playerProxy.transform.position + new Vector3(0f, 1.2f, 8f));
                }

                // Check pickups
                for (int i = _pickups.Count - 1; i >= 0; i--)
                {
                    var pk = _pickups[i];
                    if (pk == null) { _pickups.RemoveAt(i); continue; }
                    pk.transform.Rotate(Vector3.up, 180f * dt, Space.World);
                    if (_playerProxy != null && Vector3.Distance(_playerProxy.transform.position + Vector3.up * 0.8f, pk.transform.position) < 1.8f)
                    {
                        _kibdaCollected++;
                        MoneyManager.AddScore(200, "كبدة!");
                        AudioManager.Play("pickup", 0.9f, 1.2f);
                        GameInput.Rumble(0.15f, 0.35f, 0.08f);
                        Destroy(pk);
                        _pickups.RemoveAt(i);
                    }
                }

                // Check obstacles
                for (int i = _obstacles.Count - 1; i >= 0; i--)
                {
                    var ob = _obstacles[i];
                    if (ob == null) { _obstacles.RemoveAt(i); continue; }
                    if (_invuln <= 0f && _playerProxy != null)
                    {
                        Vector3 d = _playerProxy.transform.position - ob.transform.position;
                        if (Mathf.Abs(d.z) < 1.1f && Mathf.Abs(d.x) < 1.25f && _yOffset < 1.15f)
                        {
                            _hits++;
                            _invuln = 1.2f;
                            AudioManager.Play("hit", 0.85f);
                            GameInput.Rumble(0.55f, 0.45f, 0.22f);
                            UIManager.ComicPop("طاخ! نورس!", UIKit.Red);
                        }
                    }
                }

                yield return null;
            }

            // Cleanup spawned props
            AudioManager.PopMusic();
            ClearProps();

            // Return straight through the Freska umbrella back into Cairo!
            if (p != null)
            {
                var cc = p.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = true;
            }
            if (camCtrl != null) camCtrl.enabled = true;
            gm?.Unlock(this);

            // Award Alexandria rewards!
            GameManager.Instance.Run.sideQuestsDone++;
            MoneyManager.Break200("alexandria_trip");
            MoneyManager.AddScore(3000, "إنجاز إسكندرية!");
            if (p != null) p.SpeedMultiplier = Mathf.Max(p.SpeedMultiplier, 1.16f);

            ModeSwitchManager.Instance?.ExitSetpiece3D("رجعت شارع المحطة!", arenaRoot, () =>
            {
                UIManager.MamaToast($"كبدة ×{_kibdaCollected}! +3000 نقطة!", null);
            });

            _running = false;
        }

        void SpawnTrackProps()
        {
            ClearProps();
            var umbMat = MaterialLibrary.Get(Pal.H("#E53935"), 0.3f);
            var kibdaMat = MaterialLibrary.Emissive(UIKit.Gold, 1.7f);
            float totalLen = duration * forwardSpeed * 1.15f;

            for (float z = 24f; z < totalLen; z += 18f)
            {
                int obsLane = Random.Range(-1, 2);
                int pickLane = (obsLane == 0) ? (Random.value < 0.5f ? -1 : 1) : 0;

                var ob = WorldKit.Box(arenaRoot.transform, "Obstacle", new Vector3(_origin.x + obsLane * laneWidth, _origin.y + 0.7f, _origin.z + z),
                    new Vector3(2.2f, 1.3f, 1.2f), umbMat, false);
                _obstacles.Add(ob);

                var pk = WorldKit.Cyl(arenaRoot.transform, "KibdaPickup", new Vector3(_origin.x + pickLane * laneWidth, _origin.y + 1.0f, _origin.z + z),
                    0.75f, 0.25f, kibdaMat, false, Quaternion.Euler(90, 0, 0));
                _pickups.Add(pk);
            }
        }

        void ClearProps()
        {
            foreach (var g in _obstacles) if (g != null) Destroy(g);
            foreach (var g in _pickups) if (g != null) Destroy(g);
            _obstacles.Clear();
            _pickups.Clear();
        }
    }
}
