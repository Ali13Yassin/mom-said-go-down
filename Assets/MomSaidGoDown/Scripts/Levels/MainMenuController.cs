using UnityEngine;

namespace MomGame
{
    /// <summary>Main menu scene: shows the menu UI over a slowly panning street backdrop.</summary>
    public class MainMenuController : MonoBehaviour
    {
        public Transform cameraPivot;
        public float speed = 4f;
        float _t;

        void Start()
        {
            if (GameManager.Instance != null) GameManager.Instance.SetPaused(false);
            UIManager.Instance.ShowMainMenu();
        }

        void Update()
        {
            if (cameraPivot == null) return;
            _t += Time.unscaledDeltaTime;
            cameraPivot.localRotation = Quaternion.Euler(0, Mathf.Sin(_t * 0.08f) * 18f * speed / 4f, 0);
        }
    }
}
