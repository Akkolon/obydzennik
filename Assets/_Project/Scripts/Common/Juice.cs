using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public static class Juice
    {
        public static void Vibrate()
        {
            if (!GameSettings.Haptics) return;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }

        public static void Shake(float strength = 0.15f, float duration = 0.2f)
        {
            var camera = Camera.main;
            if (camera == null) return;
            camera.transform.DOComplete();
            camera.transform.DOShakePosition(duration, strength, 20, 90f, false, true).SetLink(camera.gameObject);
        }

        public static void KillSafe(this Tween tween, bool complete = false)
        {
            if (tween != null && tween.IsActive()) tween.Kill(complete);
        }
    }
}
